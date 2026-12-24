namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public readonly struct PresentationTaskInputRequest(Func<IUniAgent, string, PresentationTaskInput> capture, string key)
	{
		private readonly Func<IUniAgent, string, PresentationTaskInput> capture = capture;

		private readonly string key = key;

		internal PresentationTaskInput Capture(IUniAgent owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			Func<IUniAgent, string, PresentationTaskInput> func = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 3:
				{
					Func<IUniAgent, string, PresentationTaskInput> func2 = capture;
					if (func2 == null)
					{
						func = func2;
						num = 2;
					}
					else
					{
						func = func2;
						num = 1;
					}
					continue;
				}
				case 1:
					return func(owner, key);
				}
				break;
			}
			TraceRt.E0((478978941));
			goto IL_0020;
		}
	}
}
