using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GirlSoulList : UIBaseNode
{
	protected class UIB_UIN_GirlSoulList
	{
		public ExLoopVerticalScrollRect soulList { get; protected set; }

		public ExButtonBack closeBtn { get; protected set; }

		public virtual void InitBinding(ObjectBinding binding)
		{
			binding.TryGetVariableValue<ExLoopVerticalScrollRect>("soulList", out var value);
			soulList = value;
			binding.TryGetVariableValue<ExButtonBack>("closeBtn", out var value2);
			closeBtn = value2;
		}
	}

	private LoopScrollAdapter<UIN_GirlSoulItem> _loopSoulList;

	private readonly List<SoulData> _souls = new List<SoulData>();

	private Action<int> _soulSelectedCallback;

	protected UIB_UIN_GirlSoulList ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GirlSoulList();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_loopSoulList = InitLoopScroll<UIN_GirlSoulItem>(ui.soulList, OnSoulChanged);
		_loopSoulList.InitSelector(UnitSelectType.ByExToggle, OnSoulSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.closeBtn.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_soulSelectedCallback = null;
	}

	public void Open(IReadOnlyList<SoulData> souls, int selectedSoulId, Action<int> soulSelectedCallback)
	{
		if (_loopSoulList == null)
		{
			LogGame.LogError("UIN_GirlSoulList打开失败，灵魂列表未完成初始化。");
			return;
		}
		_souls.Clear();
		if (souls != null)
		{
			for (int i = 0; i < souls.Count; i++)
			{
				_souls.Add(souls.get_Item(i));
			}
		}
		_souls.Sort(SoulModuleUtil.SortSoulList);
		_soulSelectedCallback = soulSelectedCallback;
		int num = FindSoulIndex(selectedSoulId);
		if (num < 0 && _souls.Count > 0)
		{
			num = 0;
		}
		Show();
		_loopSoulList.RefillCells(_souls.Count, num);
	}

	public void Close()
	{
		_souls.Clear();
		_soulSelectedCallback = null;
		Hide();
	}

	public void HideDirectly()
	{
		Close();
	}

	private void OnSoulChanged(UIN_GirlSoulItem item, int index)
	{
		if (!IsValidSoulIndex(index))
		{
			item.Clear();
		}
		else
		{
			item.Refresh(_souls.get_Item(index));
		}
	}

	private void OnSoulSelected(int index, UIN_GirlSoulItem item, bool isOn)
	{
		if (isActive)
		{
			item?.SetSelected(isOn);
			if (isOn && IsValidSoulIndex(index))
			{
				_soulSelectedCallback?.Invoke(_souls.get_Item(index).cid);
			}
		}
	}

	private int FindSoulIndex(int soulId)
	{
		return _souls.FindIndex((SoulData soul) => soul.cid == soulId);
	}

	private bool IsValidSoulIndex(int index)
	{
		if (index >= 0)
		{
			return index < _souls.Count;
		}
		return false;
	}
}
