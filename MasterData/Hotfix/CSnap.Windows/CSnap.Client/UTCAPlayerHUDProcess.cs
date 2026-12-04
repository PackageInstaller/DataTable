using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Client;

public class UTCAPlayerHUDProcess : IUTCAModelProcess<UTCAPlayerHUDCreateParam>, IUTCAModelProcessBase, IResetable, IUTCARequestData
{
	private Entity ownerCache;

	private UTCARoleDataCollection _roleDataCollection;

	private bool isListener;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAPlayerHUDCreateParam>> monoOperators { get; set; }

	public UTCAPlayerHUDCreateParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>(OnChangeRole);
	}

	public void InitProgress()
	{
		foreach (IUTCAMonoOperator<UTCAPlayerHUDCreateParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void OnUTCAStart()
	{
		AddListener();
		RefreshUI(EPropertyEnum.MaxHealth);
		RefreshUI(EPropertyEnum.MaxArmor);
		RefreshUI(EPropertyEnum.Health);
		RefreshUI(EPropertyEnum.Armor);
	}

	public void OnUTCAPause()
	{
		RemoveListener();
	}

	public void DisposeProgress()
	{
		_roleDataCollection = null;
	}

	public void Reset()
	{
		DisposeProgress();
	}

	private void OnChangeRole()
	{
		RemoveListener();
		AddListener();
		RefreshUI(EPropertyEnum.MaxHealth);
		RefreshUI(EPropertyEnum.MaxArmor);
		RefreshUI(EPropertyEnum.Health);
		RefreshUI(EPropertyEnum.Armor);
	}

	private void AddListener()
	{
		ownerCache = _roleDataCollection.role;
		if (!isListener && ownerCache != null)
		{
			isListener = true;
			ownerCache.GetComponent<PropertyComponent, Game>()?.RegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
			ownerCache.GetComponent<PropertyComponent, Game>()?.RegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnCharacterMaxHealthChange);
			ownerCache.GetComponent<PropertyComponent, Game>()?.RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
			ownerCache.GetComponent<PropertyComponent, Game>()?.RegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnCharacterMaxArmorChange);
			RefreshUI(EPropertyEnum.None);
		}
	}

	private void RemoveListener()
	{
		if (ownerCache != null)
		{
			isListener = false;
			ownerCache.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
			ownerCache.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnCharacterMaxHealthChange);
			ownerCache.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
			ownerCache.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnCharacterMaxArmorChange);
			ownerCache = null;
		}
	}

	private void OnCharacterMaxHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.MaxHealth);
	}

	private void OnCharacterHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.Health);
	}

	private void OnCharacterMaxArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.MaxArmor);
	}

	private void OnCharacterArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.Armor);
	}

	private void RefreshUI(EPropertyEnum type)
	{
		controller?.SendProcessCallBack(() =>
		{
			if (Param == null || monoOperators == null)
			{
				return;
			}
			Param.type = type;
			foreach (IUTCAMonoOperator<UTCAPlayerHUDCreateParam> monoOperator in monoOperators)
			{
				monoOperator.OperateMono(Param);
			}
		});
	}
}
