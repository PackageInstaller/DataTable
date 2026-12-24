namespace Game.Base.Debug
{
	internal static class UniScriptLogger
	{
		private static readonly List<Game.Base.UniScript.CanvasCore.Services.Logger.LogHandler> subscribers = new List<Game.Base.UniScript.CanvasCore.Services.Logger.LogHandler>();

		internal static void AddListener(Game.Base.UniScript.CanvasCore.Services.Logger.LogHandler callback)
		{
			subscribers.Add(callback);
		}

		internal static void RemoveListener(Game.Base.UniScript.CanvasCore.Services.Logger.LogHandler callback)
		{
			subscribers.Remove(callback);
		}

		internal unsafe static void Write(LogLevel type, object message, string tag, object context)
		{
			int num = 5;
			ref Game.Base.UniScript.CanvasCore.Services.Logger.Message reference2 = default;
			Game.Base.UniScript.CanvasCore.Services.Logger.Message message2 = default;
			ref Game.Base.UniScript.CanvasCore.Services.Logger.Message reference3 = default;
			object text2 = default;
			while (true)
			{
				ref Game.Base.UniScript.CanvasCore.Services.Logger.Message reference;
				string text;
				switch (num)
				{
				case 1:
					reference = ref reference2;
					text = "NULL";
					goto IL_0148;
				case 7:
					if (message == null)
					{
						reference2 = ref message2;
						num = 1;
					}
					else
					{
						reference2 = ref message2;
						num = 3;
					}
					break;
				default:
					if (subscribers.Count > 0)
					{
						num = 2;
						break;
					}
					goto IL_024a;
				case 2:
					message2 = new Game.Base.UniScript.CanvasCore.Services.Logger.Message
					{
						type = type
					};
					num = ((!(message is Exception)) ? 7 : 4);
					break;
				case 0:
					reference3.text = (string)text2;
					goto IL_0097;
				case 4:
				{
					Exception ex = (Exception)message;
					message2.text = ZString.Concat((string)(ex.Message), (string)("\n"), (string)(((IEnumerable<string>)(ex.StackTrace.Split((char)ExprUtility.Add((-201418147), (201418157)), (StringSplitOptions)(0)))).FirstOrDefault()));
					goto IL_0097;
				}
				case 3:
					reference = ref reference2;
					text = message.ToString();
					goto IL_0148;
				case 6:
					{
						message2.tag = tag;
						((Game.Base.UniScript.CanvasCore.Services.Logger.Message*)((nint)(&message2)))->context = (context);
						bool flag = (byte)(0) != 0;
						List<Game.Base.UniScript.CanvasCore.Services.Logger.LogHandler>.Enumerator enumerator = subscribers.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01b6:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										flag = (byte)(1) != 0;
										goto end_IL_018d;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_018d;
									}
									if (enumerator.Current(message2))
									{
										num = 1;
										continue;
									}
									goto IL_01b6;
									continue;
									end_IL_018d:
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
						if (flag)
						{
							num = 2;
							goto IL_021f;
						}
						goto IL_024a;
					}
					IL_024a:
					num = 3;
					goto IL_021f;
					IL_021f:
					while (true)
					{
						switch (num)
						{
						case 0:
							tag = ZString.Format((string)("<b>({0} {1})</b>"), (string)(tag), (string)(type.ToString()));
							goto IL_02a9;
						case 3:
							num = ((!string.IsNullOrEmpty(tag)) ? 0 : 1);
							continue;
						case 1:
							tag = ZString.Format((string)("<b>({0})</b>"), (string)(type.ToString()));
							goto IL_02a9;
						case 4:
							{
								UniScriptLogger.ForwardToUnity((LogLevel)((int)type), (message), (string)(tag), (context));
								return;
							}
							IL_02a9:
							num = 4;
							continue;
						}
						break;
					}
					if (type != (LogLevel)5)
					{
						return;
					}
					goto IL_024a;
					IL_0097:
					num = 6;
					break;
					IL_0148:
					text2 = text;
					reference3 = ref reference;
					num = 0;
					break;
				}
			}
		}

		private static void ForwardToUnity(LogLevel type, object message, string tag, object context)
		{
			int num = 5;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Error((string)(text));
					return;
				case 4:
					Log.Info((string)(text));
					return;
				default:
					num = ((!(message is Exception)) ? 2 : 6);
					break;
				case 0:
					Log.Warning((string)(text));
					return;
				case 2:
					text = ZString.Format((string)("{0}{1}"), (string)(tag), (message));
					num = (type - 2) switch
					{
						LogLevel.Debug => 0, 
						LogLevel.Trace => 4, 
						LogLevel.Information => 3, 
						_ => 1, 
					};
					break;
				case 6:
					Log.Error((Exception)((Exception)message));
					return;
				case 1:
					Log.Info((string)(text));
					return;
				}
			}
		}
	}
}
