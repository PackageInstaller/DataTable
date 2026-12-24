namespace VGame.UniScript.Impl
{
	public class CLIP_ImmediatelyHandler : EventClipHandler<CLIP_Immediately>
	{
		public override void OnEnter(CLIP_Immediately clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 2;
			goto IL_0008;
			IL_0008:
			Action<EventClip> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
				{
					Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
					if (onTriggerEvent == null)
					{
						action = onTriggerEvent;
						num = 1;
					}
					else
					{
						action = onTriggerEvent;
						num = 3;
					}
					continue;
				}
				case 3:
					action(clip);
					return;
				}
				break;
			}
			TraceRt.E0((23689532));
			goto IL_0029;
		}
	}
}
