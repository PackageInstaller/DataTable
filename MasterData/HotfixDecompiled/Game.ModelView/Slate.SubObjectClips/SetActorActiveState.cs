namespace Slate.SubObjectClips
{
	[Attachable(new System.Type[] { typeof(SubObjectPathTrack) })]
	[Description("Set a child actor active state (visibility) for a period of time or permantentely if length is zero.")]
	public class SetActorActiveState : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		public ActiveState activeState = (ActiveState)ExprUtility.Xor((-2097817526), (-2097817525));

		private bool hasRecord;

		private bool lastState;

		private bool currentState;

		private bool temporary;

		private GameObject claimTarget;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		private SubObjectPathTrack track => (SubObjectPathTrack)((Slate.ActionClip)(this)).parent;

		public override string info => $"{activeState} Actor";

		protected virtual bool ActiveCondition()
		{
			return activeState == (ActiveState)(1);
		}

		protected override void OnEnter()
		{
			int num = 6;
			GameObject gameObject = default;
			SetActorActiveState setActorActiveState3 = default;
			SetActorActiveState setActorActiveState = default;
			int num2 = default;
			while (true)
			{
				SetActorActiveState setActorActiveState2;
				bool flag;
				switch (num)
				{
				case 9:
					lastState = ((GameObject)(gameObject)).activeSelf;
					goto IL_0108;
				case 2:
					((GameObject)(gameObject)).SetActive(((currentState ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00ad;
				default:
					gameObject = ((SubObjectPathTrack)(((Slate.SubObjectClips.SetActorActiveState)(this)).track)).TargetGameObject;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 1:
					setActorActiveState2 = setActorActiveState3;
					flag = ((Slate.SubObjectClips.SetActorActiveState)(this)).ActiveCondition();
					goto IL_018b;
				case 8:
					if (!hasRecord)
					{
						num = 9;
						break;
					}
					goto IL_0108;
				case 5:
					if (activeState != (ActiveState)2)
					{
						setActorActiveState3 = this;
						num = 1;
					}
					else
					{
						setActorActiveState3 = this;
						num = 0;
					}
					break;
				case 3:
					((Slate.SubObjectClips.SetActorActiveState)(this)).AcquireClaim((GameObject)(gameObject));
					goto IL_00ad;
				case 0:
					setActorActiveState2 = setActorActiveState3;
					flag = (((GameObject)(gameObject)).activeSelf ? 1 : 0) == 0;
					goto IL_018b;
				case 10:
					setActorActiveState.currentState = (byte)num2 != 0;
					num = ((!temporary) ? 2 : 3);
					break;
				case 4:
					temporary = ((Slate.ActionClip)(this)).length > 1913848805;
					if (temporary)
					{
						num = 8;
						break;
					}
					goto IL_0108;
				case 7:
					{
						Log.Info((string)(ZString.Format((string)("[SetActorActiveState]OnEnter, activeState:{0}"), (Slate.ActiveState)((int)activeState))));
						return;
					}
					IL_018b:
					num2 = (flag ? 1 : 0);
					setActorActiveState = setActorActiveState2;
					num = 10;
					break;
					IL_0108:
					num = 5;
					break;
					IL_00ad:
					num = 7;
					break;
				}
			}
		}

		protected override void OnExit()
		{
			int num = 1;
			GameObject gameObject2 = default;
			object obj3 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj5;
				switch (num)
				{
				case 0:
				{
					GameObject gameObject = ((SubObjectPathTrack)(((Slate.SubObjectClips.SetActorActiveState)(this)).track)).TargetGameObject;
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						obj3 = "[SetActorActiveState]OnExit, target obj:{0}, temporary:{1}, currentState:{2}";
						num = 5;
					}
					else
					{
						gameObject2 = gameObject;
						obj3 = "[SetActorActiveState]OnExit, target obj:{0}, temporary:{1}, currentState:{2}";
						num = 3;
					}
					break;
				}
				case 5:
					obj4 = obj3;
					obj5 = null;
					goto IL_00a5;
				case 4:
					((Slate.SubObjectClips.SetActorActiveState)(this)).ReleaseClaim();
					goto IL_0026;
				case 3:
					obj4 = obj3;
					obj5 = ((UnityEngine.Object)(gameObject2)).name;
					goto IL_00a5;
				default:
					if (temporary)
					{
						num = 4;
						break;
					}
					goto IL_0026;
				case 2:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), ((temporary ? ((byte)1) : ((byte)0))) != 0, ((lastState ? ((byte)1) : ((byte)0))) != 0)));
						return;
					}
					IL_0026:
					num = 0;
					break;
					IL_00a5:
					obj2 = obj5;
					obj = obj4;
					num = 2;
					break;
				}
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Slate.SubObjectClips.SetActorActiveState)(this)).AcquireClaim((GameObject)(gameObject));
					return;
				case 2:
					if (temporary)
					{
						num = 1;
						continue;
					}
					return;
				}
				gameObject = ((SubObjectPathTrack)(((Slate.SubObjectClips.SetActorActiveState)(this)).track)).TargetGameObject;
				if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Slate.SubObjectClips.SetActorActiveState)(this)).ReleaseClaim();
					return;
				case 3:
					return;
				default:
					num = (temporary ? 4 : 1);
					break;
				case 1:
				{
					GameObject gameObject2 = ((SubObjectPathTrack)(((Slate.SubObjectClips.SetActorActiveState)(this)).track)).TargetGameObject;
					if ((object)gameObject2 == null)
					{
						gameObject = gameObject2;
						num = 3;
					}
					else
					{
						gameObject = gameObject2;
						num = 2;
					}
					break;
				}
				case 2:
					((GameObject)(gameObject)).SetActive(((lastState ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		protected override void OnRootDisabled()
		{
			int num = 1;
			object obj5 = default;
			GameObject gameObject2 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj3;
				switch (num)
				{
				case 0:
					obj4 = obj5;
					obj3 = ((UnityEngine.Object)(gameObject2)).name;
					goto IL_00f6;
				case 4:
					obj4 = obj5;
					obj3 = null;
					goto IL_00f6;
				case 2:
					if (!Application.isPlaying)
					{
						num = 3;
						break;
					}
					goto IL_004a;
				case 5:
					if (temporary)
					{
						num = 2;
						break;
					}
					goto IL_004a;
				case 6:
				{
					GameObject gameObject = ((SubObjectPathTrack)(((Slate.SubObjectClips.SetActorActiveState)(this)).track)).TargetGameObject;
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						obj5 = "[SetActorActiveState]OnRootDisabled, target obj:{0}, temporary:{1}, currentState:{2}";
						num = 4;
					}
					else
					{
						gameObject2 = gameObject;
						obj5 = "[SetActorActiveState]OnRootDisabled, target obj:{0}, temporary:{1}, currentState:{2}";
						num = 0;
					}
					break;
				}
				case 3:
					((Slate.SubObjectClips.SetActorActiveState)(this)).ReleaseClaim();
					goto IL_004a;
				default:
					if (!(UnityEngine.Object)(((SubObjectPathTrack)(((Slate.SubObjectClips.SetActorActiveState)(this)).track)).TargetGameObject) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 7:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), ((temporary ? ((byte)1) : ((byte)0))) != 0, ((lastState ? ((byte)1) : ((byte)0))) != 0)));
						return;
					}
					IL_00f6:
					obj2 = obj3;
					obj = obj4;
					num = 7;
					break;
					IL_004a:
					num = 6;
					break;
				}
			}
		}

		protected override void OnRootDestroyed()
		{
			int num = 0;
			GameObject gameObject = default;
			object obj2 = default;
			IDirector director = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					if (((Transform)(((GameObject)(claimTarget)).transform)).IsChildOf((Transform)(((GameObject)(gameObject)).transform)))
					{
						num = 2;
						continue;
					}
					goto IL_0062;
				case 2:
					claimTarget = null;
					goto IL_0062;
				case 4:
					gameObject = (GameObject)obj2;
					if ((UnityEngine.Object)(claimTarget) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0062;
				case 5:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_0062;
				case 7:
					obj = null;
					goto IL_00ef;
				case 3:
					obj = ((Slate.IDirector)(director)).context;
					goto IL_00ef;
				case 1:
					{
						((Slate.SubObjectClips.SetActorActiveState)(this)).ReleaseClaim();
						return;
					}
					IL_0062:
					num = 1;
					continue;
					IL_00ef:
					obj2 = obj;
					num = 4;
					continue;
				}
				IDirector director2 = ((Slate.ActionClip)(this)).root;
				if (director2 == null)
				{
					director = director2;
					num = 7;
				}
				else
				{
					director = director2;
					num = 3;
				}
			}
		}

		private void AcquireClaim(GameObject go)
		{
			claimTarget = go;
			SubObjectActiveStateClaims.Acquire((GameObject)(go), (this), ((currentState ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ReleaseClaim()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(claimTarget) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					SubObjectActiveStateClaims.Release((GameObject)(claimTarget), (this));
					claimTarget = null;
					return;
				}
				num = 0;
			}
		}
	}
}
