namespace Slate.ActionClips
{
	[Name("手身穿插IK规避配置")]
	[Attachable(new System.Type[] { typeof(CHandCollisionIKEvadeTrack) })]
	[Category("C类编辑器")]
	public class CHandCollisionIKEvadeClip : BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CHandCollisionIKEvadeClip <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CHandCollisionIKEvadeClip cHandCollisionIKEvadeClip = <>4__this;
				try
				{
					int num = 4;
					CharacterPerformMaster characterPerformMaster = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 3:
							((CharacterPerformMaster)(characterPerformMaster)).HandIKBlendIn((cHandCollisionIKEvadeClip));
							num = 10;
							continue;
						default:
							if (!(UnityEngine.Object)(cHandCollisionIKEvadeClip.performer))
							{
								num = 0;
								continue;
							}
							goto IL_014f;
						case 0:
							cHandCollisionIKEvadeClip.performer = ((Slate.ActionClip)(cHandCollisionIKEvadeClip)).GetActor();
							goto IL_014f;
						case 10:
							if (!((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(cHandCollisionIKEvadeClip)).GetCfg().isUseCustomConfig)
							{
								num = 8;
								continue;
							}
							goto IL_0109;
						case 1:
							num = (((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(cHandCollisionIKEvadeClip)).GetCfg().enable ? 3 : 5);
							continue;
						case 6:
							characterPerformMaster = (CharacterPerformMaster)obj2;
							if ((UnityEngine.Object)(characterPerformMaster) == (UnityEngine.Object)(null))
							{
								break;
							}
							num = 1;
							continue;
						case 5:
							((CharacterPerformMaster)(characterPerformMaster)).HandIKForceBlendOut();
							break;
						case 9:
							obj = ((GameObject)(cHandCollisionIKEvadeClip.performer)).GetComponent<CharacterPerformMaster>();
							goto IL_01af;
						case 8:
							((CHandCollisionIKEvadeClip)(cHandCollisionIKEvadeClip)).ReloadDefaultConfig();
							goto IL_0109;
						case 2:
							if (!(UnityEngine.Object)(cHandCollisionIKEvadeClip.performer) != (UnityEngine.Object)(null))
							{
								obj = null;
								goto IL_01af;
							}
							num = 9;
							continue;
						case 7:
							{
								characterPerformMaster.ikControlType = ((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(cHandCollisionIKEvadeClip)).GetCfg().ikControlType;
								CHandCollisionIKEvadeParam cHandCollisionIKEvadeParam = ((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(cHandCollisionIKEvadeClip)).GetCfg();
								cHandCollisionIKEvadeClip._toConfig = new HandIKConfig
								{
									BreastColliCenterOffset = cHandCollisionIKEvadeParam.breastColliCenterOffset,
									BreastColliRadius = cHandCollisionIKEvadeParam.breastColliRadius,
									WaistColliCenterOffset = cHandCollisionIKEvadeParam.waistColliCenterOffset,
									WaistColliRadius = cHandCollisionIKEvadeParam.waistColliRadius,
									SkirtColliCenterOffset = cHandCollisionIKEvadeParam.skirtColliCenterOffset,
									SkirtColliRadius = cHandCollisionIKEvadeParam.skirtColliRadius,
									HandOffsetLeft = cHandCollisionIKEvadeParam.handOffsetLeft,
									ElbowTargetLeft = cHandCollisionIKEvadeParam.elbowTarget,
									HandOffsetRight = cHandCollisionIKEvadeParam.handOffsetRight,
									ElbowTargetRight = cHandCollisionIKEvadeParam.elbowTargetRight
								};
								((CharacterPerformMaster)(characterPerformMaster)).SetHandIKConfig(in *(HandIKConfig*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cHandCollisionIKEvadeClip._toConfig)), (((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(cHandCollisionIKEvadeClip)).GetCfg().transitionDuration));
								break;
							}
							IL_014f:
							num = 2;
							continue;
							IL_0109:
							num = 7;
							continue;
							IL_01af:
							obj2 = obj;
							num = 6;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private GameObject performer;

		[NonSerialized]
		private HandIKConfig _toConfig;

		public override string info
		{
			get
			{
				switch (0)
				{
				default:
					if (!((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(this)).GetCfg().enable)
					{
						return "关闭";
					}
					return "开启";
				}
			}
		}

		protected override void OnCreate()
		{
			((CHandCollisionIKEvadeClip)(this)).ReloadDefaultConfig();
		}

		protected override void OnRootDestroyed()
		{
			int num = 1;
			CharacterPerformMaster characterPerformMaster = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					obj = ((GameObject)(performer)).GetComponent<CharacterPerformMaster>();
					goto IL_0096;
				case 0:
					((CharacterPerformMaster)(characterPerformMaster)).HandIKBlendOut((this), (((byte)(1))) != 0);
					return;
				case 3:
					characterPerformMaster = (CharacterPerformMaster)obj2;
					if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				default:
					{
						((Slate.ActionClip)(this)).OnRootDestroyed();
						if (!(UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
						{
							obj = null;
							goto IL_0096;
						}
						num = 2;
						break;
					}
					IL_0096:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__6))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CHandCollisionIKEvadeClip.<OnEnterAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReloadDefaultConfig()
		{
			HandIKConfig handIKConfig = ((CHandCollisionIKEvadeClip)(this)).GetWaistColliOffset();
			((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(this)).GetCfg().waistColliCenterOffset = handIKConfig.WaistColliCenterOffset;
			((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(this)).GetCfg().waistColliRadius = handIKConfig.WaistColliRadius;
			((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(this)).GetCfg().skirtColliCenterOffset = handIKConfig.SkirtColliCenterOffset;
			((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(this)).GetCfg().skirtColliRadius = handIKConfig.SkirtColliRadius;
			((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(this)).GetCfg().breastColliCenterOffset = handIKConfig.BreastColliCenterOffset;
			((BaseDialogueActorActionClip<CHandCollisionIKEvadeParam>)(this)).GetCfg().breastColliRadius = handIKConfig.BreastColliRadius;
		}

		public HandIKConfig GetWaistColliOffset()
		{
			int num = 1;
			IDirectable directable2 = default;
			DialogueActorGroup dialogueActorGroup = default;
			object obj = default;
			CCollTable cCollTable = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					obj2 = ((Slate.IDirectable)(directable2)).parent;
					goto IL_0252;
				case 2:
					dialogueActorGroup = obj as DialogueActorGroup;
					if ((UnityEngine.Object)(dialogueActorGroup) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0064;
				case 4:
					obj2 = null;
					goto IL_0252;
				case 6:
					return new HandIKConfig
					{
						WaistColliCenterOffset = 
						{
							x = ((Vector)(((CCollTable)(cCollTable)).WaistOffset)).X,
							y = ((Vector)(((CCollTable)(cCollTable)).WaistOffset)).Y,
							z = ((Vector)(((CCollTable)(cCollTable)).WaistOffset)).Z
						},
						BreastColliCenterOffset = 
						{
							x = ((Vector)(((CCollTable)(cCollTable)).BreastOffset)).X,
							y = ((Vector)(((CCollTable)(cCollTable)).BreastOffset)).Y,
							z = ((Vector)(((CCollTable)(cCollTable)).BreastOffset)).Z
						},
						WaistColliRadius = ((CCollTable)(cCollTable)).WaistRadius,
						BreastColliRadius = ((CCollTable)(cCollTable)).BreastRadius,
						SkirtColliCenterOffset = 
						{
							x = ((Vector)(((CCollTable)(cCollTable)).SkirtOffset)).X,
							y = ((Vector)(((CCollTable)(cCollTable)).SkirtOffset)).Y,
							z = ((Vector)(((CCollTable)(cCollTable)).SkirtOffset)).Z
						},
						SkirtColliRadius = ((CCollTable)(cCollTable)).SkirtRadius
					};
				default:
				{
					IDirectable directable = ((Slate.ActionClip)(this)).parent;
					if (directable == null)
					{
						directable2 = directable;
						num = 4;
					}
					else
					{
						directable2 = directable;
						num = 5;
					}
					break;
				}
				case 0:
				{
					int characterID = dialogueActorGroup.CharacterID;
					cCollTable = ((TbColl)(((Tables)(CfgManager.tables)).TbColl)).GetOrDefault((characterID));
					if (cCollTable != null)
					{
						num = 6;
						break;
					}
					goto IL_0064;
				}
				case 3:
					{
						return default;
					}
					IL_0252:
					obj = obj2;
					num = 2;
					break;
					IL_0064:
					num = 3;
					break;
				}
			}
		}
	}
}
