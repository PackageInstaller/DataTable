namespace VGame.UniScript.Impl
{
	public class CLIP_SpotLightHandler : AActionClipHandler<CLIP_SpotLight>
	{
		public override void OnEnter(CLIP_SpotLight clip)
		{
			object obj;
			if (clip == null)
			{
				obj = null;
				goto IL_00bd;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			SpotLightTimelineTrack spotLightTimelineTrack = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((GameObject)(((SpotLightTimelineTrack)(spotLightTimelineTrack)).LightGo)).SetActive((((byte)(1))) != 0);
					return;
				case 2:
					num = ((UnityEngine.Object)(((SpotLightTimelineTrack)(spotLightTimelineTrack)).LightGo) == (UnityEngine.Object)(null) ? 0 : 4);
					continue;
				case 3:
					spotLightTimelineTrack = obj2 as SpotLightTimelineTrack;
					if (spotLightTimelineTrack != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					((PooledLightTimelineTrack)(spotLightTimelineTrack)).MarkPendingClip((KeyableActionClip)(clip));
					return;
				}
				break;
			}
			obj = ((Game.Base.UniScript.TL.ActionClip)(clip)).parent;
			goto IL_00bd;
			IL_00bd:
			obj2 = obj;
			num = 3;
			goto IL_0008;
		}

		public override void OnExit(CLIP_SpotLight clip)
		{
			object obj;
			if (clip == null)
			{
				obj = null;
				goto IL_0150;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			SpotLightTimelineTrack spotLightTimelineTrack = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					TraceRt.ViewEnter((1119339801 ^ 0x4A50217F));
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(clip)).endTime;
					TraceRt.ViewExit();
					SpotLightTimelineTrack spotLightTimelineTrack2 = spotLightTimelineTrack;
					TraceRt.ViewEnter((378894154));
					FP fP2 = ((TimelineTrack)(spotLightTimelineTrack2)).endTime;
					TraceRt.ViewExit();
					if ((fP) < (fP2))
					{
						goto IL_002f;
					}
					return;
				}
				case 0:
					spotLightTimelineTrack = obj2 as SpotLightTimelineTrack;
					if (spotLightTimelineTrack != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					num = ((UnityEngine.Object)(((SpotLightTimelineTrack)(spotLightTimelineTrack)).LightGo) == (UnityEngine.Object)(null) ? 6 : 5);
					continue;
				case 5:
					if (spotLightTimelineTrack.bKeepLightOnExit)
					{
						num = 3;
						continue;
					}
					goto IL_002f;
				case 4:
					((GameObject)(((SpotLightTimelineTrack)(spotLightTimelineTrack)).LightGo)).SetActive((((byte)(0))) != 0);
					return;
				case 6:
					{
						((PooledLightTimelineTrack)(spotLightTimelineTrack)).ClearPendingClip((KeyableActionClip)(clip));
						return;
					}
					IL_002f:
					num = 4;
					continue;
				}
				break;
			}
			obj = ((Game.Base.UniScript.TL.ActionClip)(clip)).parent;
			goto IL_0150;
			IL_0150:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}
	}
}
