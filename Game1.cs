using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CelesteLikeDemo
{
    public class Game1 : Game
    {
        // 管理 GraphicsDevice / 窗口设置 TODO: 为什么没用？？？
        // 负责创建/管理 GraphicsDevice，控制窗口大小、全屏等
        private GraphicsDeviceManager _graphics;
        // 批量绘制精灵的对象
        // 2D 渲染的核心，用它把纹理画到屏幕上（Begin() / Draw() / End()）。
        private SpriteBatch _spriteBatch;

        // Player
        // 玩家贴图（demo 中用纯色方块）
        // 在 demo 中是 1x1 的白色像素，通过 Draw 时传一个矩形来拉伸成任意大小（常用技巧）。
        private Texture2D _playerTexture;
        // 玩家位置
        private Vector2 _playerPos;
        // 玩家速度
        private Vector2 _velocity;
        // 是否在地面（用于控制能否跳跃）
        private bool _isOnGround;

        // Platform
        // 平台贴图
        private Texture2D _platformTexture;
        // 平台矩形（位置 + 尺寸）
        private Rectangle _platform;

        // Constants
        private const float Gravity = 0.5f;
        private const float JumpStrength = -10f;
        private const float MoveSpeed = 1f;

        // 构造函数，做少量初始化
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        // 在这里可以初始化游戏状态（位置、关卡数据等）。此时 GraphicsDevice 已准备好
        protected override void Initialize()
        {
            // 位置
            _playerPos = new Vector2(100, 100);
            // 平台
            _platform = new Rectangle(50, 400, 700, 40);

            base.Initialize();
        }

        // 加载资源（贴图，音频，字体等）
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // 实际游戏通常在这里用 Content.Load<Texture2D>("player") 加载文件，而不是动态生成
            // Player (20x20 white square)
            _playerTexture = new Texture2D(GraphicsDevice, 20, 20);
            Color[] pdata = new Color[20 * 20];
            for (int i = 0; i < pdata.Length; i++) pdata[i] = Color.Crimson;
            _playerTexture.SetData(pdata);

            // Platform (simple rectangle)
            _platformTexture = new Texture2D(GraphicsDevice, 1, 1);
            _platformTexture.SetData(new[] { Color.White });
        }

        // gameTime.TotalGameTime：自游戏开始以来的总时间（累计）。
        // gameTime.ElapsedGameTime：上一次 Update 到这次 Update 的时间间隔（即 dt），在做物理计算时非常重要。
        // 以下为主循环，不断交替 Update 和 Draw
        // 处理输入、更新物理与游戏逻辑
        protected override void Update(GameTime gameTime)
        {
            // 读取输入
            var kstate = Keyboard.GetState();
            if (kstate.IsKeyDown(Keys.Escape))
                Exit();

            // 移动
            if (kstate.IsKeyDown(Keys.Left) || kstate.IsKeyDown(Keys.A))
                _velocity.X = -MoveSpeed;
            else if (kstate.IsKeyDown(Keys.Right) || kstate.IsKeyDown(Keys.D))
                _velocity.X = MoveSpeed;
            else
                _velocity.X = 0;

            // 跳跃
            if (kstate.IsKeyDown(Keys.Space) && _isOnGround)
            {
                _velocity.Y = JumpStrength;
                _isOnGround = false;
            }

            // 每帧加重力
            _velocity.Y += Gravity;

            // 更新位置
            _playerPos += _velocity;

            // 碰撞检测与修正：示例是用 Rectangle.Intersects 与平台相交则把玩家 Y 放到平台上方并设置速度为 0
            // Simple collision with platform
            Rectangle playerRect = new Rectangle((int)_playerPos.X, (int)_playerPos.Y, 20, 20);
            if (playerRect.Intersects(_platform))
            {
                _playerPos.Y = _platform.Y - 20;
                _velocity.Y = 0;
                _isOnGround = true;
            }

            base.Update(gameTime);
        }

        // 渲染当前帧
        protected override void Draw(GameTime gameTime)
        {
            // 清屏
            GraphicsDevice.Clear(Color.CornflowerBlue);
            // 批量绘制
            _spriteBatch.Begin();
            _spriteBatch.Draw(_platformTexture, _platform, Color.Gray);
            _spriteBatch.Draw(_playerTexture, _playerPos, Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

// Game 有两个和时间相关的重要设置：IsFixedTimeStep（是否用固定时间步更新，默认通常为 true）和 TargetElapsedTime（目标每帧时间，默认 1/60 秒）。
// 这会影响 Update 被调用的频率以及 GameTime.ElapsedGameTime 的值。


// MonoGame 的默认屏幕坐标原点在左上角，X 向右，Y 向下。
// Vector2 表示位置（浮点），Rectangle 用整数（可能有精度/截断问题）。