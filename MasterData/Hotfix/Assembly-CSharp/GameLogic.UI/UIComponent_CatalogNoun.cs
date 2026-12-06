using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_CatalogNoun : UIComponentBase
{
	public UIWidget uiWidget_content;

	public Animation uiAnim_content;

	public UI2DSprite uiSprite_bg;

	public UILabel uiLabel_name;

	public UILayoutTable uiLayout;

	public GameObject uiObj_role;

	public UIGrid uiGrid_role;

	public UIPanel uiPanel_role;

	public GameObject uiObj_context;

	private List<UIComponent_CatalogRole> _listRole = new List<UIComponent_CatalogRole>();

	private List<UIComponent_CatalogContext> _listContext = new List<UIComponent_CatalogContext>();

	private GameData_CatalogNouns _data;

	private List<GameData_CatalogRoles> _listRoleData = new List<GameData_CatalogRoles>();

	private bool _fold = true;

	public int ID
	{
		get
		{
			if (_data == null)
			{
				return 0;
			}
			return _data.ID;
		}
	}

	public override void Reset()
	{
		_data = null;
		_listRoleData.Clear();
		Fold();
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogNouns_ClickDetail>()?.Invoke(_data.ID);
		}
	}

	public void RefreshData(GameData_CatalogNouns nounData, int depth)
	{
		if (nounData == null)
		{
			return;
		}
		_data = nounData;
		uiPanel_role.depth = depth;
		_listRoleData.Clear();
		if (!string.IsNullOrEmpty(nounData.chara))
		{
			string[] array = nounData.chara.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out var result);
				GameData_CatalogRoles data = Singleton<DataHub>.Get().GetData<GameData_CatalogRoles>(result);
				if (data != null)
				{
					_listRoleData.Add(data);
				}
			}
		}
		uiSprite_bg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CatalogNouns.GetSprite(nounData.texture);
		uiLabel_name.text = nounData.name;
		Fold();
	}

	public void CheckFold()
	{
		if (_fold)
		{
			Unfold();
		}
		else
		{
			Fold();
		}
	}

	public void Fold()
	{
		_fold = true;
		ClearComponent();
		GLMisc.SetActive(uiObj_role, in_enable: false);
		uiLayout.Reposition();
	}

	public void Unfold()
	{
		_fold = false;
		ClearComponent();
		if (_listRoleData != null && _listRoleData.Count > 0)
		{
			GLMisc.SetActive(uiObj_role, in_enable: true);
			for (int i = 0; i < _listRoleData.Count; i++)
			{
				UIComponent_CatalogRole uIComponent = GLMisc.GetUIComponent<UIComponent_CatalogRole>(Name_UIComponent.UIComponent_CatalogRole, uiGrid_role.transform);
				if (uIComponent == null)
				{
					return;
				}
				uIComponent.RefreshData(_listRoleData.get_Item(i));
				_listRole.Add(uIComponent);
			}
			GLMisc.ResetDraggablePanelPosition_hori(uiPanel_role);
			uiGrid_role.Reposition();
		}
		else
		{
			GLMisc.SetActive(uiObj_role, in_enable: false);
		}
		if (_data != null && _data.context != null)
		{
			for (int j = 0; j < _data.context.Length; j++)
			{
				string[] array = _data.context[j].Split(';');
				if (array.Length >= 2)
				{
					UIComponent_CatalogContext uIComponent2 = GLMisc.GetUIComponent<UIComponent_CatalogContext>(Name_UIComponent.UIComponent_CatalogContext, uiObj_context.transform);
					if (!(uIComponent2 == null))
					{
						uIComponent2.RefreshData(array[0], array[1]);
						_listContext.Add(uIComponent2);
					}
				}
			}
		}
		uiLayout.Reposition();
	}

	public void PlayShow()
	{
		uiAnim_content.Play();
	}

	public void PlayHide()
	{
		uiWidget_content.alpha = 0f;
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listRole.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listRole.get_Item(i));
		}
		_listRole.Clear();
		for (int j = 0; j < _listContext.Count; j++)
		{
			GLMisc.ReleaseUIComponent(_listContext.get_Item(j));
		}
		_listContext.Clear();
	}
}
