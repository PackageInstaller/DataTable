using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OutDebugBlock : UIBaseNode
{
	protected class UIB_UIN_OutDebugBlock
	{
		public ExButton button_05 { get; protected set; }

		public ExButton button_01 { get; protected set; }

		public ExButton button_03 { get; protected set; }

		public ExButton button_02 { get; protected set; }

		public ExButton button_04 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_05", out var value);
			button_05 = value;
			__binding.TryGetVariableValue<ExButton>("button_01", out var value2);
			button_01 = value2;
			__binding.TryGetVariableValue<ExButton>("button_03", out var value3);
			button_03 = value3;
			__binding.TryGetVariableValue<ExButton>("button_02", out var value4);
			button_02 = value4;
			__binding.TryGetVariableValue<ExButton>("button_04", out var value5);
			button_04 = value5;
		}
	}

	private List<int> records = ListPool<int>.Get();

	private readonly int[] keys = new int[4] { 1, 2, 3, 4 };

	protected UIB_UIN_OutDebugBlock ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_OutDebugBlock();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		gameObject.GetOrAddComponent<CanvasGroup>().alpha = (Debug.isDebugBuild ? 1f : 0.01f);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_01.onClick.AddListener(OnClickBtn1);
		ui.button_02.onClick.AddListener(OnClickBtn2);
		ui.button_03.onClick.AddListener(OnClickBtn3);
		ui.button_04.onClick.AddListener(OnClickBtn4);
		ui.button_05.onClick.AddListener(OnClickBtn5);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		if (records != null)
		{
			ListPool<int>.Put(records);
		}
		records = null;
	}

	public new void Show()
	{
		base.Show();
	}

	private void OnClickBtn1()
	{
		records.Add(1);
	}

	private void OnClickBtn2()
	{
		records.Add(3);
	}

	private void OnClickBtn3()
	{
		records.Add(4);
	}

	private void OnClickBtn4()
	{
		records.Add(2);
	}

	private void OnClickBtn5()
	{
		int[] array = records.ToArray();
		records.Clear();
		if (Debug.isDebugBuild || IsSureKeys(array))
		{
			OpenUI<UIDevelopSetting>();
		}
	}

	private bool IsSureKeys(int[] records)
	{
		if (records.Length != 4)
		{
			return false;
		}
		for (int i = 0; i < keys.Length; i++)
		{
			if (keys[i] != records[i])
			{
				return false;
			}
		}
		return true;
	}
}
