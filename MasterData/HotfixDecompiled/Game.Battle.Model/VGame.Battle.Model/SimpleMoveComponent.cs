namespace VGame.Battle.Model
{
	public class SimpleMoveComponent : Entity, IAwake, IUpdate, IFixedUpdate, IReset, IBattleLogicComponent
	{
		public FP _rotationVelocity;

		public TSVector OtherAddVelocity;

		public FP RotateSmoothTime;

		public TSVector TargetVelocity;

		public TSVector TargetDirection;

		public bool RotateFace;

		public TSVector OnceVelocity;

		public EVelocitySource VelocitySource;

		public FP puppetSpeed;

		public bool bOverrideSelfPosOffset;

		public TSVector OverrideSelfPosOffset;

		public TSVector _SelfPosOffset;

		public FP Gravity
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				FP fP = default;
				SimpleMoveComponent simpleMoveComponent = default;
				while (true)
				{
					SimpleMoveComponent simpleMoveComponent2;
					FP fP2;
					switch (num)
					{
					default:
						simpleMoveComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							simpleMoveComponent = simpleMoveComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						simpleMoveComponent2 = simpleMoveComponent;
						fP2 = __TraceHelpers.W_FP((fP), (2602588));
						goto IL_004a;
					case 1:
						{
							simpleMoveComponent.<Gravity>k__BackingField = fP;
							return;
						}
						IL_004a:
						fP = fP2;
						simpleMoveComponent = simpleMoveComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public FP GravityRate
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				SimpleMoveComponent simpleMoveComponent = default;
				FP fP = default;
				while (true)
				{
					SimpleMoveComponent simpleMoveComponent2;
					FP fP2;
					switch (num)
					{
					case 1:
						simpleMoveComponent2 = simpleMoveComponent;
						fP2 = __TraceHelpers.W_FP((fP), (0x44927D58 ^ 1231906663));
						goto IL_0050;
					default:
						simpleMoveComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							simpleMoveComponent = simpleMoveComponent2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 2:
						{
							simpleMoveComponent.<GravityRate>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						simpleMoveComponent = simpleMoveComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public FP FrictionRate
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				SimpleMoveComponent simpleMoveComponent = default;
				FP fP = default;
				while (true)
				{
					SimpleMoveComponent simpleMoveComponent2;
					FP fP2;
					switch (num)
					{
					case 2:
						simpleMoveComponent2 = simpleMoveComponent;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((-691153427), (-2042472001))));
						goto IL_0059;
					default:
						simpleMoveComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							simpleMoveComponent = simpleMoveComponent2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 1:
						{
							simpleMoveComponent.<FrictionRate>k__BackingField = fP;
							return;
						}
						IL_0059:
						fP = fP2;
						simpleMoveComponent = simpleMoveComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public FP FrictionAcceleration
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				SimpleMoveComponent simpleMoveComponent = default;
				FP fP = default;
				while (true)
				{
					SimpleMoveComponent simpleMoveComponent2;
					FP fP2;
					switch (num)
					{
					case 1:
						simpleMoveComponent2 = simpleMoveComponent;
						fP2 = __TraceHelpers.W_FP((fP), (318098046));
						goto IL_0050;
					default:
						simpleMoveComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							simpleMoveComponent = simpleMoveComponent2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							simpleMoveComponent.<FrictionAcceleration>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						simpleMoveComponent = simpleMoveComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public FP Acceleration
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				FP fP = default;
				SimpleMoveComponent simpleMoveComponent = default;
				while (true)
				{
					SimpleMoveComponent simpleMoveComponent2;
					FP fP2;
					switch (num)
					{
					default:
						simpleMoveComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							simpleMoveComponent = simpleMoveComponent2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 1:
						simpleMoveComponent2 = simpleMoveComponent;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((340750171), (533433096))));
						goto IL_0059;
					case 2:
						{
							simpleMoveComponent.<Acceleration>k__BackingField = fP;
							return;
						}
						IL_0059:
						fP = fP2;
						simpleMoveComponent = simpleMoveComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public TSVector SelfPosOffset
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return OverrideSelfPosOffset;
					case 1:
						return _SelfPosOffset;
					}
					num = ((!bOverrideSelfPosOffset) ? 1 : 0);
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0033;
				IL_0033:
				num = 1;
				goto IL_0008;
				IL_0008:
				SimpleMoveComponent simpleMoveComponent = default;
				TSVector tSVector = default;
				while (true)
				{
					SimpleMoveComponent simpleMoveComponent2;
					TSVector tSVector2;
					switch (num)
					{
					case 0:
						simpleMoveComponent2 = simpleMoveComponent;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (81215756));
						goto IL_0082;
					case 1:
						simpleMoveComponent2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							simpleMoveComponent = simpleMoveComponent2;
							num = 0;
							continue;
						}
						goto IL_0082;
					case 3:
						{
							simpleMoveComponent._SelfPosOffset = tSVector;
							return;
						}
						IL_0082:
						tSVector = tSVector2;
						simpleMoveComponent = simpleMoveComponent2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((-1873555975), (1704856471))));
				goto IL_0033;
			}
		}

		public TSVector SelfAgainstOffset
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				SimpleMoveComponent simpleMoveComponent = default;
				TSVector tSVector = default;
				while (true)
				{
					SimpleMoveComponent simpleMoveComponent2;
					TSVector tSVector2;
					switch (num)
					{
					case 1:
						simpleMoveComponent2 = simpleMoveComponent;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (458879266));
						goto IL_0050;
					default:
						simpleMoveComponent2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							simpleMoveComponent = simpleMoveComponent2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 2:
						{
							simpleMoveComponent.<SelfAgainstOffset>k__BackingField = tSVector;
							return;
						}
						IL_0050:
						tSVector = tSVector2;
						simpleMoveComponent = simpleMoveComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public SimpleMoveComponent()
		{
			GravityRate = (FP)(1);
			FrictionRate = (FP)(1);
			FrictionAcceleration = (FP)(18);
			RotateFace = (byte)(1) != 0;
			Acceleration = (FP)(100000);
			puppetSpeed = (FP)(5);
			OverrideSelfPosOffset = TSVector.zero;
			_SelfPosOffset = TSVector.zero;
			base..ctor();
		}
	}
}
