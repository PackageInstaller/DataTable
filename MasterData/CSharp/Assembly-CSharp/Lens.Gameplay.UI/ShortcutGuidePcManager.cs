using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ShortcutGuidePcManager : BasePlay<EShortcutGuidePcEvent>
{
	private List<ShortcutGuidePcParams> m_shortcutGuidePcParams;

	private readonly Dictionary<int, bool> m_shortcutGuidePcActiveStates = new Dictionary<int, bool>();

	public bool isDirty;

	public bool isPc;

	public static bool isForbid = false;

	public bool isStorying;

	private bool isUpdateing;

	private ShortcutGuidePcUIPanel m_ShortcutGuidePcUIPanel;

	private Dictionary<int, ShortcutGuidePcStatus> dic;

	private static readonly List<int> m_ExcludedForGamepad = new List<int> { 20 };

	public static bool IsPadHideHUDShortcutText = false;

	private bool isHideForPad;

	public List<ShortcutGuidePcParams> shortcutGuidePcParams => m_shortcutGuidePcParams;

	protected override void OnCreate()
	{
		base.OnCreate();
		isPc = AppConfigManager.IsPcPlatformForUI;
		if (isPc)
		{
			dic = new Dictionary<int, ShortcutGuidePcStatus>
			{
				{
					0,
					ShortcutGuidePcStatus.All
				},
				{
					1,
					ShortcutGuidePcStatus.None
				},
				{
					2,
					ShortcutGuidePcStatus.None
				},
				{
					4,
					ShortcutGuidePcStatus.Right
				},
				{
					8,
					ShortcutGuidePcStatus.None
				},
				{
					16,
					ShortcutGuidePcStatus.None
				},
				{
					32,
					ShortcutGuidePcStatus.None
				},
				{
					34,
					ShortcutGuidePcStatus.None
				},
				{
					64,
					ShortcutGuidePcStatus.None
				},
				{
					128,
					ShortcutGuidePcStatus.None
				},
				{
					256,
					ShortcutGuidePcStatus.None
				},
				{
					512,
					ShortcutGuidePcStatus.None
				},
				{
					1024,
					ShortcutGuidePcStatus.None
				}
			};
			m_shortcutGuidePcParams = new List<ShortcutGuidePcParams>();
			ExternalManager.AddEvent(EExternalEventType.ShortcutGuidePcChange, EventShortcutGuidePcChange);
			ExternalManager.AddEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, EventShortcutGuidePcShowUiPanel);
			ExternalManager.AddEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, EventShortcutGuidePcHideUiPanel);
			ExternalManager.AddEvent(EExternalEventType.ShortcutGuidePcActive, EventShortcutGuidePcActive);
			ExternalManager.AddEvent(EExternalEventType.ShortcutGuidePcDirty, EventShortcutGuidePcDirty);
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnMountStateChange);
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnStoryStart);
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryEnd, OnStoryEnd);
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		if (isPc)
		{
			if (m_shortcutGuidePcParams != null)
			{
				m_shortcutGuidePcParams.Clear();
			}
			m_shortcutGuidePcActiveStates.Clear();
			UpdateSource.RemoveUpdateEventHandler(OnUpdate);
			ExternalManager.RemoveEvent(EExternalEventType.ShortcutGuidePcChange, EventShortcutGuidePcChange);
			ExternalManager.RemoveEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, EventShortcutGuidePcShowUiPanel);
			ExternalManager.RemoveEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, EventShortcutGuidePcHideUiPanel);
			ExternalManager.RemoveEvent(EExternalEventType.ShortcutGuidePcActive, EventShortcutGuidePcActive);
			ExternalManager.RemoveEvent(EExternalEventType.ShortcutGuidePcDirty, EventShortcutGuidePcDirty);
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnMountStateChange);
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnStoryStart);
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryEnd, OnStoryEnd);
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		}
	}

	public void EventShortcutGuidePcChange(BaseEventArgs data)
	{
		if (!(data is ModuleShortcutGuideEventArgs e))
		{
			return;
		}
		int tdId = 0;
		bool flag = false;
		bool flag2;
		if (e.isLuaEvent)
		{
			tdId = e.luaTable.Get<int>("tdId");
			flag2 = e.luaTable.Get<bool>("isAdd");
			if (e.luaTable.ContainsKey("isGray"))
			{
				flag = e.luaTable.Get<bool>("isGray");
			}
		}
		else
		{
			tdId = e.tdId;
			flag2 = e.isAdd;
			flag = e.isGray;
		}
		ShortcutGuidePcParams shortcutGuidePcParams = m_shortcutGuidePcParams.Find((ShortcutGuidePcParams _) => _.tdId == tdId);
		if (flag2)
		{
			if (shortcutGuidePcParams == null)
			{
				bool isHide = m_shortcutGuidePcActiveStates.TryGetValue(tdId, out var value) & value;
				m_shortcutGuidePcParams.Add(new ShortcutGuidePcParams
				{
					tdId = tdId,
					isGray = flag,
					isHide = isHide
				});
				isDirty = true;
			}
			else if (shortcutGuidePcParams.isGray != flag)
			{
				shortcutGuidePcParams.isGray = flag;
				isDirty = true;
			}
		}
		else if (shortcutGuidePcParams != null)
		{
			m_shortcutGuidePcParams.Remove(shortcutGuidePcParams);
			isDirty = true;
		}
		if (isDirty)
		{
			int count = m_shortcutGuidePcParams.Count;
			if (count > 0 && !isUpdateing)
			{
				UpdateSource.AddUpdateEventHandler(OnUpdate, "ShortcutGuidePcManager");
				isUpdateing = true;
			}
			if (count == 0 && isUpdateing)
			{
				OnUpdate();
				UpdateSource.RemoveUpdateEventHandler(OnUpdate);
				isUpdateing = false;
			}
		}
	}

	public void EventShortcutGuidePcActive(BaseEventArgs data)
	{
		if (!(data is ModuleShortcutGuideActiveEventArgs e))
		{
			return;
		}
		int tdId = 0;
		bool flag = false;
		if (e.isLuaEvent)
		{
			tdId = e.luaTable.Get<int>("tdId");
			flag = e.luaTable.Get<bool>("isHide");
		}
		else
		{
			tdId = e.tdId;
			flag = e.isHide;
		}
		m_shortcutGuidePcActiveStates.set_Item(tdId, flag);
		ShortcutGuidePcParams shortcutGuidePcParams = m_shortcutGuidePcParams.Find((ShortcutGuidePcParams _) => _.tdId == tdId);
		if (shortcutGuidePcParams != null && shortcutGuidePcParams.isHide != flag)
		{
			shortcutGuidePcParams.isHide = flag;
			isDirty = true;
			if (!isUpdateing)
			{
				UpdateSource.AddUpdateEventHandler(OnUpdate, "ShortcutGuidePcManager");
				isUpdateing = true;
			}
		}
	}

	public void EventShortcutGuidePcShowUiPanel(BaseEventArgs data)
	{
		if (data is ModuleShortcutGuidePcUiPanelEventArgs e)
		{
			ShortcutGuidePcUIPanel shortcutGuidePcUIPanel = ShortcutGuidePcUIPanel.None;
			shortcutGuidePcUIPanel = ((!e.isLuaEvent) ? e.m_shortcutGuidePcUiPanel : ((ShortcutGuidePcUIPanel)e.luaTable.Get<int>("shortcutGuidePcUiPanel")));
			ShowShortcutGuidePcUIPanel(shortcutGuidePcUIPanel);
		}
	}

	public void EventShortcutGuidePcHideUiPanel(BaseEventArgs data)
	{
		if (data is ModuleShortcutGuidePcUiPanelEventArgs e)
		{
			ShortcutGuidePcUIPanel shortcutGuidePcUIPanel = ShortcutGuidePcUIPanel.None;
			shortcutGuidePcUIPanel = ((!e.isLuaEvent) ? e.m_shortcutGuidePcUiPanel : ((ShortcutGuidePcUIPanel)e.luaTable.Get<int>("shortcutGuidePcUiPanel")));
			CloseShortcutGuidePcUIPanel(shortcutGuidePcUIPanel);
		}
	}

	public List<ShortcutGuidePcParams> GetShortcutGuidePcParams(EShortcutGuidePcType type)
	{
		m_shortcutGuidePcParams.Sort((ShortcutGuidePcParams a, ShortcutGuidePcParams b) =>
		{
			TDPcButtonHint data2 = TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetData(a.tdId);
			TDPcButtonHint data3 = TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetData(b.tdId);
			return data2.order.CompareTo(data3.order);
		});
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ShortcutGuidePcParams shortcutGuidePcParam in m_shortcutGuidePcParams)
		{
			stringBuilder.AppendLine($"配置id：{shortcutGuidePcParam.tdId}，是否置灰：{shortcutGuidePcParam.isGray}，是否隐藏：{shortcutGuidePcParam.isHide}");
		}
		List<ShortcutGuidePcParams> list = new List<ShortcutGuidePcParams>();
		EWorldType? eWorldType = AzurWorld.proxyCenter?.curProxy?.proxyType;
		bool flag = InputManager.IsEnableGamePad && eWorldType.HasValue && eWorldType.Value == EWorldType.HomeDorm;
		bool flag2 = (AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance())?.IsActive ?? false;
		foreach (ShortcutGuidePcParams shortcutGuidePcParam2 in m_shortcutGuidePcParams)
		{
			if ((!InputManager.IsEnableGamePad || !m_ExcludedForGamepad.Contains(shortcutGuidePcParam2.tdId)) && (!flag || shortcutGuidePcParam2.tdId != 204) && (!flag2 || shortcutGuidePcParam2.tdId != 20) && !shortcutGuidePcParam2.isHide)
			{
				TDPcButtonHint data = TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetData(shortcutGuidePcParam2.tdId);
				if (!(data == null) && data.type == (int)type)
				{
					list.Add(shortcutGuidePcParam2);
				}
			}
		}
		return list;
	}

	public void EventShortcutGuidePcDirty(BaseEventArgs data)
	{
		if (data is ModuleShortcutGuideDirtyEventArgs e)
		{
			if (e.isLuaEvent)
			{
				isDirty = e.luaTable?.Get<bool>("isDirty") ?? false;
			}
			else
			{
				isDirty = e.isDirty;
			}
			if (!InputManager.IsEnableGamePad || (!IsPadHideHUDShortcutText && isHideForPad))
			{
				isHideForPad = false;
			}
		}
	}

	private void OnControlSchemeChange(BaseEventArgs data)
	{
		isDirty |= IsPadHideHUDShortcutText;
		if (!InputManager.IsEnableGamePad || (!IsPadHideHUDShortcutText && isHideForPad))
		{
			isHideForPad = false;
		}
	}

	private void OnMountStateChange(BaseEventArgs arg)
	{
		RefreshMainControl();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshMainControl();
	}

	private void RefreshMainControl()
	{
		if (LuaShitManager.PlayerManager.DoFunc<bool>("inMountFly") || AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
		{
			ShowShortcutGuidePcUIPanel(ShortcutGuidePcUIPanel.ControlMount);
		}
		else
		{
			CloseShortcutGuidePcUIPanel(ShortcutGuidePcUIPanel.ControlMount);
		}
	}

	public List<SingleShortcutParams> AnalysizeShortcutDesc(string input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		List<SingleShortcutParams> list = new List<SingleShortcutParams>();
		int num = 0;
		int num2 = 0;
		while (num2 < input.Length)
		{
			int num3 = input.IndexOf("<actionkey", num2, StringComparison.Ordinal);
			if (num3 < 0)
			{
				break;
			}
			string text;
			string text2;
			EShortcutGuideType guideViewType;
			if (string.CompareOrdinal(input, num3, "<actionkey>", 0, "<actionkey>".Length) == 0)
			{
				text = "<actionkey>";
				text2 = "</actionkey>";
				guideViewType = EShortcutGuideType.keyBg;
			}
			else if (string.CompareOrdinal(input, num3, "<actionkeyhold>", 0, "<actionkeyhold>".Length) == 0)
			{
				text = "<actionkeyhold>";
				text2 = "</actionkeyhold>";
				guideViewType = EShortcutGuideType.keyLong;
			}
			else
			{
				if (string.CompareOrdinal(input, num3, "<actionkeydouble>", 0, "<actionkeydouble>".Length) != 0)
				{
					num2 = num3 + 1;
					continue;
				}
				text = "<actionkeydouble>";
				text2 = "</actionkeydouble>";
				guideViewType = EShortcutGuideType.keyDouble;
			}
			int num4 = num3 + text.Length;
			num2 = num4;
			int num5 = input.IndexOf(text2, num4, StringComparison.Ordinal);
			if (num5 < 0 || input.IndexOf('\n', num4, num5 - num4) >= 0)
			{
				continue;
			}
			if (num3 > num)
			{
				list.Add(new SingleShortcutParams
				{
					guideViewType = EShortcutGuideType.txtTip,
					keyDesc = input.Substring(num, num3 - num)
				});
			}
			string text3 = (InputManager.IsEnableGamePad ? input.Substring(num4, num5 - num4) : null);
			if (text3 != null && InputManager.IsSpecialGamepadKey(text3))
			{
				list.Add(new SingleShortcutParams
				{
					guideViewType = guideViewType,
					keyDesc = text3
				});
			}
			else
			{
				int num6 = num5;
				while (num6 > num4 && input.get_Chars(num6 - 1) != '/')
				{
					num6--;
				}
				string text4 = ((text3 != null && num6 == num4) ? text3 : input.Substring(num6, num5 - num6));
				int num7 = 0;
				foreach (string shortcutKeyDescription in InputManager.GetShortcutKeyDescriptions(text4))
				{
					if (num7 > 0)
					{
						list.Add(new SingleShortcutParams
						{
							guideViewType = EShortcutGuideType.txtTip,
							keyDesc = (InputManager.IsEnableGamePad ? "+" : "/")
						});
					}
					num7++;
					list.Add(new SingleShortcutParams
					{
						guideViewType = guideViewType,
						keyDesc = shortcutKeyDescription,
						keyCode = text4
					});
				}
			}
			num = num5 + text2.Length;
			num2 = num;
		}
		if (num < input.Length)
		{
			list.Add(new SingleShortcutParams
			{
				guideViewType = EShortcutGuideType.txtTip,
				keyDesc = input.Substring(num)
			});
		}
		return list;
	}

	public static void ShowSingleShortcut(int id, bool isAdd, bool isGray)
	{
		ModuleShortcutGuideEventArgs e = new ModuleShortcutGuideEventArgs();
		e.isLuaEvent = false;
		e.tdId = id;
		e.isAdd = isAdd;
		e.isGray = isGray;
		ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcChange, e);
	}

	public static void SetShortcutActive(int id, bool isActive)
	{
		ModuleShortcutGuideActiveEventArgs e = new ModuleShortcutGuideActiveEventArgs();
		e.isLuaEvent = false;
		e.tdId = id;
		e.isHide = !isActive;
		ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcActive, e);
	}

	public static void SetPadHideHUDShortcutText(bool isHide)
	{
		IsPadHideHUDShortcutText = isHide;
		ModuleShortcutGuideDirtyEventArgs arg = new ModuleShortcutGuideDirtyEventArgs
		{
			isLuaEvent = false,
			isDirty = true
		};
		ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcDirty, arg);
	}

	public void OnUpdate()
	{
		if (!isDirty)
		{
			return;
		}
		isDirty = false;
		Page page = UIManager.GetPage("pageShortcutGuidePc");
		isHideForPad = false;
		if (IsPadHideHUDShortcutText && InputManager.IsEnableGamePad)
		{
			UIManager.ShowOrHide("pageShortcutGuidePc", showOrHide: false);
			isHideForPad = true;
		}
		else if (m_shortcutGuidePcParams.Count > 0)
		{
			if (page == null || page.status != EUIStatus.Opened)
			{
				UIManager.Open("pageShortcutGuidePc");
				ChangeShortcutGuidePcStatus(m_ShortcutGuidePcUIPanel);
			}
			else if (page is PageShortcutGuidePc pageShortcutGuidePc)
			{
				pageShortcutGuidePc.RefreshAll();
			}
			UIManager.ShowOrHide("pageShortcutGuidePc", !isStorying);
		}
		else
		{
			UIManager.ShowOrHide("pageShortcutGuidePc", showOrHide: false);
		}
	}

	public bool IsUiPanelActive(ShortcutGuidePcUIPanel panel)
	{
		return (m_ShortcutGuidePcUIPanel & panel) != 0;
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		if (!isStorying)
		{
			isDirty = true;
			isStorying = true;
		}
	}

	private void OnStoryEnd(EStoryEvent id, VarList args)
	{
		if (isStorying && m_ShortcutGuidePcUIPanel != ShortcutGuidePcUIPanel.DialogWindow)
		{
			isDirty = true;
			isStorying = false;
		}
	}

	private void ShowShortcutGuidePcUIPanel(ShortcutGuidePcUIPanel panel)
	{
		ShortcutGuidePcUIPanel shortcutGuidePcUIPanel = m_ShortcutGuidePcUIPanel;
		m_ShortcutGuidePcUIPanel |= panel;
		if (shortcutGuidePcUIPanel != m_ShortcutGuidePcUIPanel)
		{
			ChangeShortcutGuidePcStatus(panel);
		}
	}

	private void CloseShortcutGuidePcUIPanel(ShortcutGuidePcUIPanel panel)
	{
		ShortcutGuidePcUIPanel shortcutGuidePcUIPanel = m_ShortcutGuidePcUIPanel;
		m_ShortcutGuidePcUIPanel &= ~panel;
		if (panel == ShortcutGuidePcUIPanel.DialogWindow && isStorying)
		{
			isDirty = true;
			isStorying = false;
		}
		if (shortcutGuidePcUIPanel != m_ShortcutGuidePcUIPanel)
		{
			ChangeShortcutGuidePcStatus(m_ShortcutGuidePcUIPanel);
		}
	}

	private void ChangeShortcutGuidePcStatus(ShortcutGuidePcUIPanel uiPanel)
	{
		if (dic.TryGetValue((int)uiPanel, out var value))
		{
			Page page = UIManager.GetPage("pageShortcutGuidePc");
			if (page != null && page is PageShortcutGuidePc pageShortcutGuidePc && (page.isShowed || isHideForPad))
			{
				pageShortcutGuidePc.ShowShortcutGuidePc(value);
			}
		}
	}
}
