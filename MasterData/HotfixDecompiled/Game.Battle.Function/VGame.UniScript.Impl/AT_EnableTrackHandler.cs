namespace VGame.UniScript.Impl
{
	public class AT_EnableTrackHandler : ASimpleTaskHandler<AT_EnableTrack>
	{
		protected override void OnExecute(AT_EnableTrack task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 6;
			goto IL_000b;
			IL_000b:
			ActionClip actionClip = default;
			IDirectable directable2 = default;
			IDirectable directable = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_013e;
				case 2:
				{
					IDirectable directable3 = ((ActionClip)(actionClip)).parent;
					if (directable3 == null)
					{
						directable2 = directable3;
						num = 4;
					}
					else
					{
						directable2 = directable3;
						num = 5;
					}
					continue;
				}
				case 5:
					obj = ((IDirectable)(directable2)).parent;
					goto IL_013e;
				case 8:
					directable = ((IDirectable)(obj2)).FindChild((task.trackID));
					num = ((directable != null) ? 7 : 0);
					continue;
				case 3:
					Log.Error((string)("AT_EnableTrack parent is null"));
					return;
				case 0:
					Log.Error((string)(ZString.Format((string)("track未找到，ID = {0}"), (task.trackID))));
					return;
				case 6:
					actionClip = ((Task)(task)).parent as ActionClip;
					num = ((actionClip != null) ? 2 : 3);
					continue;
				case 7:
					{
						((IDirectable)(directable)).isActive = (((byte)(1))) != 0;
						return;
					}
					IL_013e:
					obj2 = obj;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((67396927));
			goto IL_0037;
		}
	}
}
