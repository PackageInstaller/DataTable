namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class LodFeatureBase
	{
		public ImpactSceneType impactSceneType;

		public LodPlatform platforms;

		public LodFormFactor formFactors;

		public bool IsPlatformMatched
		{
			get
			{
				int num = 0;
				ETCPlatform eTCPlatform = default;
				while (true)
				{
					bool flag;
					switch (num)
					{
					default:
						eTCPlatform = AdaptiveLodMgr.GetCurrentPlatform();
						num = ((eTCPlatform != (ETCPlatform)2) ? 4 : 3);
						break;
					case 1:
						flag = (uint)ExprUtility.And(((int)platforms), (2)) > (uint)(0);
						goto IL_0110;
					case 6:
						return ((LodFeatureBase)(this)).IsFormFactorMatched;
					case 4:
						num = ((eTCPlatform != (ETCPlatform)3) ? 2 : 1);
						break;
					case 2:
						flag = ((uint)platforms & (uint)(4)) > (uint)(0);
						goto IL_0110;
					case 3:
						flag = ((uint)platforms & (uint)(1)) > (uint)(0);
						goto IL_0110;
					case 5:
						{
							return (byte)(0) != 0;
						}
						IL_0110:
						num = (flag ? 6 : 5);
						break;
					}
				}
			}
		}

		private bool IsFormFactorMatched
		{
			get
			{
				int num = 2;
				int num2 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					case 0:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 4:
						num3 = 1;
						goto IL_00ba;
					case 5:
						if (((DeviceProfileManager)(DeviceProfileManager.Instance)).IsTablet)
						{
							num3 = 2;
							goto IL_00ba;
						}
						num = 4;
						break;
					default:
						if (formFactors != 0)
						{
							num = 3;
							break;
						}
						goto IL_0081;
					case 3:
						if (((uint)formFactors & (uint)3) != (uint)3)
						{
							num = 5;
							break;
						}
						goto IL_0081;
					case 1:
						{
							LodFormFactor lodFormFactor = (LodFormFactor)num2;
							return (uint)ExprUtility.And(((int)formFactors), ((int)lodFormFactor)) > (uint)ExprUtility.Multiply((-1691519837), (0));
						}
						IL_0081:
						num = 0;
						break;
						IL_00ba:
						num2 = num3;
						num = 1;
						break;
					}
				}
			}
		}

		public virtual bool IsSupported
		{
			get
			{
								goto __obf_state_1194_default;
				__obf_state_1194_1:
					return ((LodFeatureBase)(this)).IsPreconditionMet;
				__obf_state_1194_default:
					if (((LodFeatureBase)(this)).IsPlatformMatched)
					{
						goto __obf_state_1194_2;
					}
					goto IL_002e;
				__obf_state_1194_2:
					if (((LodFeatureBase)(this)).IsSceneMatched)
					{
						goto __obf_state_1194_1;
					}
					goto IL_002e;
				__obf_state_1194_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_002e:
					goto __obf_state_1194_0;


			}
		}

		protected virtual bool IsPreconditionMet => (byte)(1) != 0;

		private bool IsSceneMatched
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						impactSceneType.HasFlag((ImpactSceneType)(4));
						num = ((impactSceneType.HasFlag((ImpactSceneType)ExprUtility.Xor((-2097817526), (-2097817525))) && UnityEngine.Rendering.Universal.RenderManager.isInBattleScene) ? 3 : 4);
						break;
					case 4:
						num = ((!impactSceneType.HasFlag((ImpactSceneType)2) || UnityEngine.Rendering.Universal.RenderManager.isInBattleScene) ? 2 : 0);
						break;
					case 3:
						return (byte)(1) != 0;
					case 0:
						return (byte)(1) != 0;
					case 2:
						return (byte)(0) != 0;
					}
				}
			}
		}

		public virtual bool CheckCanDown()
		{
			return (byte)(1) != 0;
		}

		public virtual bool CheckCanUp()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public virtual void AutoDown()
		{
		}

		public virtual void AutoUp()
		{
		}
	}
}
