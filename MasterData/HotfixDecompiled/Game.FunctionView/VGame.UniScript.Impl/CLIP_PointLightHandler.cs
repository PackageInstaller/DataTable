namespace VGame.UniScript.Impl
{
	public class CLIP_PointLightHandler : AActionClipHandler<CLIP_PointLight>
	{
		public override bool OnInitialize(CLIP_PointLight clip)
		{
			TraceRt.ViewEnter((302528395));
			bool result = ((AActionClipHandler<CLIP_PointLight>)(this)).OnInitialize((CLIP_PointLight)(clip));
			TraceRt.ViewExit();
			return result;
		}

		public override void OnEnter(CLIP_PointLight clip)
		{
			object obj;
			if (clip == null)
			{
				obj = null;
				goto IL_00ba;
			}
			int num = 2;
			goto IL_0008;
			IL_0008:
			PointLightTimelineTrack pointLightTimelineTrack = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((PooledLightTimelineTrack)(pointLightTimelineTrack)).MarkPendingClip((KeyableActionClip)(clip));
					return;
				case 4:
					num = ((!(UnityEngine.Object)(((PointLightTimelineTrack)(pointLightTimelineTrack)).PointLightGo) == (UnityEngine.Object)(null)) ? 1 : 3);
					continue;
				case 0:
					pointLightTimelineTrack = obj2 as PointLightTimelineTrack;
					if (pointLightTimelineTrack != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					((GameObject)(((PointLightTimelineTrack)(pointLightTimelineTrack)).PointLightGo)).SetActive((((byte)(1))) != 0);
					return;
				}
				break;
			}
			obj = ((Game.Base.UniScript.TL.ActionClip)(clip)).parent;
			goto IL_00ba;
			IL_00ba:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public override void OnExit(CLIP_PointLight clip)
		{
			object obj;
			if (clip == null)
			{
				obj = null;
				goto IL_014d;
			}
			int num = 1;
			goto IL_000b;
			IL_000b:
			PointLightTimelineTrack pointLightTimelineTrack = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					pointLightTimelineTrack = obj2 as PointLightTimelineTrack;
					if (pointLightTimelineTrack != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
				{
					TraceRt.ViewEnter((514231473));
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(clip)).endTime;
					TraceRt.ViewExit();
					PointLightTimelineTrack pointLightTimelineTrack2 = pointLightTimelineTrack;
					TraceRt.ViewEnter((246055171));
					FP fP2 = ((TimelineTrack)(pointLightTimelineTrack2)).endTime;
					TraceRt.ViewExit();
					if ((fP) < (fP2))
					{
						goto IL_00c1;
					}
					return;
				}
				case 0:
					num = ((!(UnityEngine.Object)(((PointLightTimelineTrack)(pointLightTimelineTrack)).PointLightGo) == (UnityEngine.Object)(null)) ? 6 : 2);
					continue;
				case 2:
					((PooledLightTimelineTrack)(pointLightTimelineTrack)).ClearPendingClip((KeyableActionClip)(clip));
					return;
				case 6:
					if (pointLightTimelineTrack.bKeepLightOnExit)
					{
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 5:
					{
						((GameObject)(((PointLightTimelineTrack)(pointLightTimelineTrack)).PointLightGo)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_00c1:
					num = 5;
					continue;
				}
				break;
			}
			obj = ((Game.Base.UniScript.TL.ActionClip)(clip)).parent;
			goto IL_014d;
			IL_014d:
			obj2 = obj;
			num = 4;
			goto IL_000b;
		}

		public override void OnUpdate(CLIP_PointLight clip, FP time)
		{
			TraceRt.ViewEnter((334030615));
			((AActionClipHandler<CLIP_PointLight>)(this)).OnUpdate((CLIP_PointLight)(clip), (time));
			TraceRt.ViewExit();
		}
	}
}
