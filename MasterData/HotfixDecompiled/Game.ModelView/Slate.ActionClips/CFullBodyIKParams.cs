namespace Slate.ActionClips
{
	[Serializable]
	public class CFullBodyIKParams
	{
		public enum IKMode
		{
			Animation,
			Custom,
			TargetBone
		}

		[SerializeField]
		public IKMode mode;

		[SerializeField]
		public bool useFullBodyIK;

		[SerializeField]
		public bool usePelvisTarget = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		public bool useHandTarget = (byte)(1) != 0;

		[SerializeField]
		public bool useFootTarget;

		[SerializeField]
		public AnimationCurve weightCurve;

		[SerializeField]
		public Vector3 pelvisPos;

		[SerializeField]
		public Vector3 pelvisRot;

		[SerializeField]
		public Vector3 leftHandPos;

		[SerializeField]
		public Vector3 leftHandRot;

		[SerializeField]
		public Vector3 rightHandPos;

		[SerializeField]
		public Vector3 rightHandRot;

		[SerializeField]
		public Vector3 leftFootPos;

		[SerializeField]
		public Vector3 leftFootRot;

		[SerializeField]
		public Vector3 rightFootPos;

		[SerializeField]
		public Vector3 rightFootRot;

		[SerializeField]
		public string pelvisBonePath;

		[SerializeField]
		public string leftHandBonePath;

		[SerializeField]
		public string rightHandBonePath;

		[SerializeField]
		public string leftFootBonePath;

		[SerializeField]
		public string rightFootBonePath;

		[SerializeField]
		public Vector3 pelvisBonePosOffset;

		[SerializeField]
		public Vector3 pelvisBoneRotOffset;

		public Vector3 leftHandBonePosOffset;

		public Vector3 leftHandBoneRotOffset;

		public Vector3 rightHandBonePosOffset;

		public Vector3 rightHandBoneRotOffset;

		public Vector3 leftFootBonePosOffset;

		public Vector3 leftFootBoneRotOffset;

		public Vector3 rightFootBonePosOffset;

		public Vector3 rightFootBoneRotOffset;

		public bool IsCustomMode => mode == (IKMode)(1);

		private bool IsTargetBoneMode => mode == (IKMode)2;

		private bool ShowPelvisSettings
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return usePelvisTarget;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!((CFullBodyIKParams)(this)).IsCustomMode) ? 1 : 2);
				}
			}
		}

		private bool ShowHandSettings
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return useHandTarget;
					case 0:
						return (byte)(0) != 0;
					}
					num = (((CFullBodyIKParams)(this)).IsCustomMode ? 1 : 0);
				}
			}
		}

		private bool ShowFootSettings
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return useFootTarget;
					case 0:
						return (byte)(0) != 0;
					}
					num = (((CFullBodyIKParams)(this)).IsCustomMode ? 2 : 0);
				}
			}
		}

		private bool ShowPelvisBonePath
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return usePelvisTarget;
					case 2:
						return (byte)(0) != 0;
					}
					num = (((CFullBodyIKParams)(this)).IsTargetBoneMode ? 1 : 2);
				}
			}
		}

		private bool ShowHandBonePath
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return useHandTarget;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!((CFullBodyIKParams)(this)).IsTargetBoneMode) ? 0 : 1);
				}
			}
		}

		private bool ShowFootBonePath
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return useFootTarget;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!((CFullBodyIKParams)(this)).IsTargetBoneMode) ? 0 : 2);
				}
			}
		}

		private static ValueDropdownList<IKMode> ModeDropdown()
		{
			ValueDropdownList<IKMode> valueDropdownList = new ValueDropdownList<IKMode>();
			((ValueDropdownList<CFullBodyIKParams.IKMode>)(valueDropdownList)).Add((string)("动画模式"), (CFullBodyIKParams.IKMode)(0));
			((ValueDropdownList<CFullBodyIKParams.IKMode>)(valueDropdownList)).Add((string)("自定义模式"), (CFullBodyIKParams.IKMode)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((ValueDropdownList<CFullBodyIKParams.IKMode>)(valueDropdownList)).Add((string)("目标骨骼模式"), (CFullBodyIKParams.IKMode)(2));
			return valueDropdownList;
		}

		public bool Claims(RigIKChain chain)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					return usePelvisTarget;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = (((uint)(chain - (1)) > (uint)(1)) ? 3 : 0);
					continue;
				case 0:
					return useHandTarget;
				case 3:
					return useFootTarget;
				}
				if (useFullBodyIK)
				{
					num = ((chain != RigIKChain.Pelvis) ? 5 : 4);
				}
				else
				{
					num = 2;
				}
			}
		}

		public void GetCustomPose(RigIKChain chain, out Vector3 position, out Vector3 euler)
		{
			switch (chain switch
			{
				RigIKChain.LeftFoot => 0, 
				RigIKChain.RightHand => 2, 
				RigIKChain.LeftHand => 3, 
				RigIKChain.Pelvis => 1, 
				_ => 4, 
			})
			{
			case 0:
				position = leftFootPos;
				euler = leftFootRot;
				break;
			case 2:
				position = rightHandPos;
				euler = rightHandRot;
				break;
			case 3:
				position = leftHandPos;
				euler = leftHandRot;
				break;
			default:
				position = pelvisPos;
				euler = pelvisRot;
				break;
			case 4:
				position = rightFootPos;
				euler = rightFootRot;
				break;
			}
		}

		public void SetCustomPose(RigIKChain chain, Vector3 position, Vector3 euler)
		{
			switch (chain switch
			{
				RigIKChain.LeftHand => 2, 
				RigIKChain.Pelvis => 3, 
				RigIKChain.LeftFoot => 4, 
				RigIKChain.RightHand => 1, 
				_ => 0, 
			})
			{
			case 2:
				leftHandPos = position;
				leftHandRot = euler;
				break;
			case 1:
				rightHandPos = position;
				rightHandRot = euler;
				break;
			default:
				pelvisPos = position;
				pelvisRot = euler;
				break;
			case 4:
				leftFootPos = position;
				leftFootRot = euler;
				break;
			case 0:
				rightFootPos = position;
				rightFootRot = euler;
				break;
			}
		}

		public void GetBoneBinding(RigIKChain chain, out string path, out Vector3 positionOffset, out Vector3 rotationOffset)
		{
			switch (chain switch
			{
				RigIKChain.LeftHand => 4, 
				RigIKChain.Pelvis => 1, 
				RigIKChain.RightHand => 0, 
				RigIKChain.LeftFoot => 2, 
				_ => 3, 
			})
			{
			case 2:
				path = leftFootBonePath;
				positionOffset = leftFootBonePosOffset;
				rotationOffset = leftFootBoneRotOffset;
				break;
			default:
				path = pelvisBonePath;
				positionOffset = pelvisBonePosOffset;
				rotationOffset = pelvisBoneRotOffset;
				break;
			case 0:
				path = rightHandBonePath;
				positionOffset = rightHandBonePosOffset;
				rotationOffset = rightHandBoneRotOffset;
				break;
			case 4:
				path = leftHandBonePath;
				positionOffset = leftHandBonePosOffset;
				rotationOffset = leftHandBoneRotOffset;
				break;
			case 3:
				path = rightFootBonePath;
				positionOffset = rightFootBonePosOffset;
				rotationOffset = rightFootBoneRotOffset;
				break;
			}
		}

		public CFullBodyIKParams()
		{
			Keyframe[] array = new Keyframe[3];
			array[ExprUtility.Multiply((-1691519837), (0))] = new Keyframe(1913848805, 1908845755, 1913848805, 1913848805);
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new Keyframe(1674237483, 1908845755, 1913848805, 1913848805);
			array[2] = new Keyframe(1908845755, 1913848805, 1913848805, 1913848805);
			weightCurve = new AnimationCurve(array);
			base..ctor();
		}
	}
}
