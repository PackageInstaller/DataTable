namespace Slate
{
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Name("引用Cutscene轨道")]
	[Description("显示另一个 Cutscene 的轨道（只读参考，不可编辑）")]
	public class ReferenceCutsceneTrack : CutsceneTrack
	{
		[SerializeField]
		private Cutscene mReferenceCutscene;

		[SerializeField]
		private string mTrackName;

		public static int TrackHeight = 32;

		public static int TrackGap = 4;

		public static int TrackHeightWithGap = 36;

		public Cutscene ReferenceCutscene
		{
			get
			{
				return mReferenceCutscene;
			}
			set
			{
				mReferenceCutscene = value;
			}
		}

		public string TrackName
		{
			get
			{
				return mTrackName;
			}
			set
			{
				mTrackName = value;
			}
		}

		public override string info => mTrackName;

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("引用Cutscene轨道");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("引用Cutscene轨道");
		}

		private float GetReferenceCutsceneTrackHeight()
		{
			int num = 1;
			Cutscene cutscene = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					cutscene = ((ReferenceCutsceneTrack)(this)).ReferenceCutscene;
					num2 = 0;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						goto IL_0018;
					}
					break;
				case 0:
				{
					List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ab:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_006a;
									}
									num = 0;
									continue;
								}
								CutsceneGroup current = enumerator.Current;
								num2 += ((CutsceneGroup)(current)).tracks.Count * TrackHeightWithGap;
								goto IL_00ab;
								continue;
								end_IL_006a:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0018:
				num = 0;
			}
			return 0 switch
			{
				_ => Mathf.Max((1009278557), (num2)), 
			};
		}
	}
}
