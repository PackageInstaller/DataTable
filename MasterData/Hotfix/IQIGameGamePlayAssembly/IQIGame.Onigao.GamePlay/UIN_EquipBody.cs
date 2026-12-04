using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipBody : UIBaseNode
{
	protected class UIB_UIN_EquipBody
	{
		public ExRawImage equipBody { get; protected set; }

		public ExButton equipBodyBtn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("equipBody", out var value);
			equipBody = value;
			__binding.TryGetVariableValue<ExButton>("equipBodyBtn", out var value2);
			equipBodyBtn = value2;
		}
	}

	private Action _onClick;

	private ListScrollAdapter<UIN_CommonDarkLightPreview> _starList;

	private int _currentStar;

	private int _previewStar;

	protected UIB_UIN_EquipBody ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipBody();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.equipBodyBtn.onClick.AddListener(OnClick);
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
		_starList = null;
	}

	public void InitStarDisplay(GameObject starTemplate)
	{
		_starList = InitListScroll<UIN_CommonDarkLightPreview>(starTemplate, OnStarChanged);
	}

	public void RefreshStars(int currentStar, int maxStar, int previewStar = 0)
	{
		if (_starList != null)
		{
			_currentStar = currentStar;
			_previewStar = previewStar;
			_starList.RefillCells(maxStar);
		}
	}

	private void OnStarChanged(UIN_CommonDarkLightPreview item, int index)
	{
		int state = 0;
		if (index < _currentStar)
		{
			state = 1;
		}
		else if (index < _previewStar)
		{
			state = 2;
		}
		item.Show(state);
	}

	public void SetCallClickView(Action onClick)
	{
		_onClick = onClick;
	}

	public void Refresh(ItemEquipmentData data)
	{
		CfgEquipSkin cfgSkin = data.cfgSkin;
		CfgItem cfgData = data.cfgData;
		string textureAssetPath = cfgSkin?.Card_fullPath ?? cfgData.EquipCard_fullPath;
		SetRawImageTexture(ui.equipBody, textureAssetPath);
		RefreshStars(data.star, data.maxStar);
		Show();
	}

	public void Refresh(UD_EquipSkin udEquipSkin)
	{
		string textureAssetPath = udEquipSkin.cfgEquipSkin?.Card_fullPath;
		SetRawImageTexture(ui.equipBody, textureAssetPath);
		RefreshStars(udEquipSkin.equipItem.star, udEquipSkin.equipItem.maxStar);
		Show();
	}

	private void OnClick()
	{
		_onClick?.Invoke();
	}
}
