namespace VGame.ModelView
{
	public class DynamicCanvasComponent : MonoBehaviour
	{
		public List<string> m_ShowPanels = new List<string>();

		public void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (ET.Singleton<ET.EventSystem>.Instance != null)
					{
						break;
					}
					return;
				case 1:
				{
					List<string>.Enumerator enumerator = m_ShowPanels.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							string current = enumerator.Current;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = current
							};
							TraceRt.ViewEnter((89752537));
							ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							((ETTask)(eTTask)).Coroutine();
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
				}
				}
				num = 1;
			}
		}
	}
}
