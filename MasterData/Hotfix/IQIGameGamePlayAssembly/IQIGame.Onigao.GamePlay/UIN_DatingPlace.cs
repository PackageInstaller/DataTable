using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_DatingPlace : UIBaseNode
{
	protected class UIB_UIN_DatingPlace
	{
		public ExImage image_Icon { get; protected set; }

		public ExText text_Name { get; protected set; }

		public GameObject tag { get; protected set; }

		public ExText text_Num { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value);
			image_Icon = value;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value2);
			text_Name = value2;
			__binding.TryGetVariableValue<GameObject>("tag", out var value3);
			tag = value3;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value4);
			text_Num = value4;
		}
	}

	protected UIB_UIN_DatingPlace ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_DatingPlace();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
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

	public void Show(int datingPlaceID, int count)
	{
		Show();
		CfgDatingPlace cfgDatingPlace = TableCenter.datingPlace.Get(datingPlaceID);
		ui.tag.SetActive(count > 0);
		ui.text_Num.text = count.ToString();
		ui.text_Name.text = cfgDatingPlace.Name;
		if (!string.IsNullOrEmpty(cfgDatingPlace.SmallImage))
		{
			SetImageSprite(ui.image_Icon, cfgDatingPlace.SmallImage_fullPath);
		}
		else
		{
			SetImageSprite(ui.image_Icon, null);
		}
	}
}
