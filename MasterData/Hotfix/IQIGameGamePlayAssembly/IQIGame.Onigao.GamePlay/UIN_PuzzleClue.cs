using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PuzzleClue : UIBaseNode
{
	protected class UIB_UIN_PuzzleClue
	{
		public ExImage image { get; protected set; }

		public RectTransform item { get; protected set; }

		public ExToggle mould_01 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<RectTransform>("item", out var value2);
			item = value2;
			__binding.TryGetVariableValue<ExToggle>("mould_01", out var value3);
			mould_01 = value3;
		}
	}

	private int _cid;

	protected UIB_UIN_PuzzleClue ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PuzzleClue();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		Vector3 vector = new Vector3(0f, ui.mould_01.isOn ? 23 : 0, 0f);
		if (ui.item.localPosition != vector)
		{
			ui.item.localPosition = Vector3.Lerp(ui.item.localPosition, vector, 0.3f);
		}
	}

	public void Refresh(int cid)
	{
		_cid = cid;
		CfgPuzzleAdvClue cfgPuzzleAdvClue = TableCenter.puzzleAdvClue.Get(_cid);
		SetImageSprite(ui.image, cfgPuzzleAdvClue.icon_fullPath);
		ui.item.localPosition = new Vector3(0f, ui.mould_01.isOn ? 23 : 0, 0f);
	}
}
