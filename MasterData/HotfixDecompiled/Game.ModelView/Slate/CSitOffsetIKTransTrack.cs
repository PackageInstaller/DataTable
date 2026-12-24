namespace Slate
{
	[Name("C类编辑器_坐姿高度偏移")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CSitOffsetIKTransTrack : ActionTrack
	{
		private GameObject _cachedActor;

		public bool ClearOffsetWhenExitTrack { get; set; } = (byte)(1) != 0;

		public override string info => "sit height offset track info";

		protected override void OnRootEnabled()
		{
			((CutsceneTrack)(this)).OnRootEnabled();
			_cachedActor = ((CutsceneTrack)(this)).actor;
		}

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_坐姿高度偏移");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_坐姿高度偏移");
		}

		protected override void OnRootDestroyed()
		{
			int num = 4;
			CharacterPerformMaster characterPerformMaster = default;
			GameObject gameObject = default;
			GameObject gameObject2 = default;
			while (true)
			{
				GameObject gameObject3;
				switch (num)
				{
				case 0:
					gameObject3 = ((CutsceneTrack)(this)).actor;
					goto IL_010e;
				case 5:
					if ((UnityEngine.Object)(_cachedActor) != (UnityEngine.Object)(null))
					{
						gameObject3 = _cachedActor;
						goto IL_010e;
					}
					num = 0;
					break;
				case 3:
					((CharacterPerformMaster)(characterPerformMaster)).ClearSitPelvisHeightOffset((((byte)(1))) != 0, (((UnityEngine.Object)(((Slate.IDirector)(((CutsceneTrack)(this)).root)).context)).GetInstanceID()));
					return;
				case 1:
					characterPerformMaster = ((GameObject)(gameObject)).GetComponent<CharacterPerformMaster>();
					if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				default:
					((CutsceneTrack)(this)).OnRootDestroyed();
					if (((CSitOffsetIKTransTrack)(this)).ClearOffsetWhenExitTrack)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					{
						gameObject = gameObject2;
						if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 1;
						break;
					}
					IL_010e:
					gameObject2 = gameObject3;
					num = 2;
					break;
				}
			}
		}
	}
}
