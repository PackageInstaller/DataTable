namespace VGame.YIUI.GM.Bat
{
	public class GMBatRecorder
	{
		private static GMBatRecorder _instance;

		public static GMBatRecorder Instance
		{
			get
			{
				int num = 0;
				GMBatRecorder result = default;
				while (true)
				{
					GMBatRecorder gMBatRecorder;
					switch (num)
					{
					default:
						gMBatRecorder = _instance;
						if (gMBatRecorder == null)
						{
							result = gMBatRecorder;
							num = 1;
							break;
						}
						goto IL_0044;
					case 1:
						gMBatRecorder = (_instance = new GMBatRecorder());
						goto IL_0044;
					case 2:
						{
							return result;
						}
						IL_0044:
						result = gMBatRecorder;
						num = 2;
						break;
					}
				}
			}
		}

		public BindableProperty<bool> IsRecording { get; } = new BindableProperty<bool>((byte)(0) != 0);

		public BindableProperty<bool> MiniButtonVisible { get; } = new BindableProperty<bool>((byte)(0) != 0);

		public GMBatGroupData CurrentDraft { get; private set; }

		public bool IsNewDraft { get; private set; }

		private GMBatRecorder()
		{
		}

		public void StartEdit(GMBatGroupData draft, bool isNew)
		{
			((GMBatRecorder)(this)).CurrentDraft = (GMBatGroupData)(draft);
			((GMBatRecorder)(this)).IsNewDraft = ((isNew ? ((byte)1) : ((byte)0))) != 0;
		}

		public void EndEdit()
		{
			((GMBatRecorder)(this)).CurrentDraft = (GMBatGroupData)(null);
			((GMBatRecorder)(this)).IsNewDraft = (((byte)(0))) != 0;
			((BindableProperty<bool>)(((GMBatRecorder)(this)).IsRecording)).SetValueAndForceNotify((((byte)(0))) != 0);
		}

		public void BeginRecording()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((GMBatRecorder)(this)).CurrentDraft == null)
					{
						return;
					}
					break;
				case 0:
					((BindableProperty<bool>)(((GMBatRecorder)(this)).IsRecording)).SetValueAndForceNotify((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void NotifyServerCmdResult(string command, bool isSuccess)
		{
						goto __obf_state_1197_default;
			__obf_state_1197_0:
				if (((GMBatRecorder)(this)).CurrentDraft == null || !isSuccess)
				{
					return;
				}
				goto __obf_state_1197_1;
			__obf_state_1197_1:
				if (!string.IsNullOrEmpty(command))
				{
					goto __obf_state_1197_3;
				}
				return;
			__obf_state_1197_default:
				if (((BindableProperty<bool>)(((GMBatRecorder)(this)).IsRecording)).Value)
				{
					goto __obf_state_1197_0;
				}
				return;
			__obf_state_1197_3:
				((GMBatRecorder)(this)).CurrentDraft.Cmds.Add(command);
				((BindableProperty<bool>)(((GMBatRecorder)(this)).IsRecording)).SetValueAndForceNotify((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("GMBatEditPanel"), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;


		}
	}
}
