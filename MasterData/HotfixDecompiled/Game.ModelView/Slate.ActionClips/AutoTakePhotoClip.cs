namespace Slate.ActionClips
{
	[Name("自动拍照")]
	[Description("自动拍照")]
	public class AutoTakePhotoClip : ActionClip
	{
		public override string info => "自动拍照";

		public override bool isValid
		{
			get
			{
				int num = 0;
				ActionTrack actionTrack = default;
				ActionClip current = default;
				while (true)
				{
					switch (num)
					{
					default:
						actionTrack = ((Slate.ActionClip)(this)).parent as ActionTrack;
						if ((object)actionTrack != null)
						{
							goto IL_0021;
						}
						break;
					case 1:
					{
						List<ActionClip>.Enumerator enumerator = ((CutsceneTrack)(actionTrack)).clips.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00da:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 2:
										if (((Slate.ActionClip)(current)).startTime < ((Slate.ActionClip)(this)).startTime)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current is TakePhotoClip)
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0060;
									}
									goto IL_00da;
									continue;
									end_IL_0060:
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
					IL_0021:
					num = 1;
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
		}

		protected override void OnEnter()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
		}
	}
}
