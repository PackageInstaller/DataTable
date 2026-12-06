using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_talent : UIComponentBase
{
	private static readonly int CENTER_NODE_WIDTH = 23;

	private static readonly int BIG_NODE_WIDTH = 30;

	[Header("节点图标")]
	public GameObject uiObj_diy;

	public UI2DSprite uiSprite_iconDIY;

	public UI2DSprite uiSprite_iconDIYBg;

	[Header("普通图标")]
	public UI2DSprite uiSprite_iconCommon;

	[Header("节点名称")]
	public UILabel uiLabel_name;

	[Header("节点连线")]
	public UI2DSprite uiSprite_pass;

	[Header("选择状态")]
	public GameObject uiObj_select;

	[Header("可激活状态")]
	public GameObject uiObj_canActive;

	public DynamicEffectLayer deffect_layer;

	public Animation _animation;

	private List<TalentNode> _talents;

	private List<UI2DSprite> _listPass = new List<UI2DSprite>();

	private UIPage_TalentTree _owner;

	private int _stage;

	public TalentNode Current
	{
		get
		{
			if (_talents == null || _stage >= _talents.Count)
			{
				return null;
			}
			return _talents.get_Item(_stage);
		}
	}

	public TalentNode Next
	{
		get
		{
			if (_talents == null || _stage + 1 >= _talents.Count)
			{
				return null;
			}
			return _talents.get_Item(_stage + 1);
		}
	}

	public int Stage => _stage;

	public override void Reset()
	{
		_stage = 0;
		_talents = null;
		for (int i = 0; i < _listPass.Count; i++)
		{
			if (!(_listPass.get_Item(i) == uiSprite_pass))
			{
				UnityEngine.Object.Destroy(_listPass.get_Item(i).gameObject);
			}
		}
		_listPass.Clear();
		_owner = null;
	}

	public void CB_Click()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_CheckDetail>()?.Invoke(this);
	}

	public void RefreshData(List<TalentNode> talents, UIPage_TalentTree owner, int treeIndex, UIPanel panel)
	{
		if (talents != null && talents.Count != 0)
		{
			_talents = talents;
			_owner = owner;
			RefreshStage();
			SetPass();
			RefreshSelect(enabled: false);
			deffect_layer.SetPanel(panel);
		}
	}

	public void RefreshStage()
	{
		for (int i = 0; i < _talents.Count; i++)
		{
			_stage = i;
			if (!_talents.get_Item(i).Active)
			{
				break;
			}
		}
		if (Current != null)
		{
			if (_talents.Count == 1)
			{
				uiLabel_name.text = Current.Data.name;
			}
			else if (Current.Active)
			{
				uiLabel_name.text = $"{Current.Data.name}\n{_stage + 1}/{_talents.Count}";
			}
			else
			{
				uiLabel_name.text = $"{Current.Data.name}\n{_stage}/{_talents.Count}";
			}
			if (string.IsNullOrEmpty(Current.Data.pic))
			{
				GLMisc.SetActive(uiSprite_iconCommon.gameObject, in_enable: true);
				GLMisc.SetActive(uiObj_diy, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiSprite_iconCommon.gameObject, in_enable: false);
				GLMisc.SetActive(uiObj_diy, in_enable: true);
				uiSprite_iconDIY.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Talent.GetSprite(Current.Data.pic);
			}
		}
	}

	public bool RefreshState()
	{
		if (Current == null)
		{
			return false;
		}
		if (Current.Active)
		{
			uiSprite_iconCommon.color = CommonColor.C_Talent_Active;
			uiSprite_iconDIY.color = CommonColor.C_FFFFFF;
			uiSprite_iconDIYBg.color = CommonColor.C_Talent_Active;
			for (int i = 0; i < _listPass.Count; i++)
			{
				_listPass.get_Item(i).color = CommonColor.C_Talent_Active;
			}
			GLMisc.SetActive(uiObj_canActive, in_enable: false);
			return true;
		}
		uiSprite_iconCommon.color = CommonColor.C_Talent_Activable;
		uiSprite_iconDIY.color = CommonColor.C_FFFFFF;
		uiSprite_iconDIY.alpha = 1f;
		uiSprite_iconDIYBg.color = CommonColor.C_Talent_Activable;
		for (int j = 0; j < _listPass.Count; j++)
		{
			_listPass.get_Item(j).color = CommonColor.C_Talent_Activable;
		}
		if (Current.Learnable)
		{
			uiSprite_iconCommon.color = CommonColor.C_Talent_Activable;
			uiSprite_iconDIY.color = CommonColor.C_Talent_ActivableDIY;
			uiSprite_iconDIY.alpha = 0.8f;
			uiSprite_iconDIYBg.color = CommonColor.C_Talent_Activable;
			for (int k = 0; k < _listPass.Count; k++)
			{
				_listPass.get_Item(k).color = CommonColor.C_Talent_Activable;
			}
			GLMisc.SetActive(uiObj_canActive, Current.Activable);
		}
		else
		{
			uiSprite_iconCommon.color = CommonColor.C_Talent_Inactive;
			uiSprite_iconDIY.color = CommonColor.C_BLACK;
			uiSprite_iconDIY.alpha = 0.8f;
			uiSprite_iconDIYBg.color = CommonColor.C_Talent_Inactive;
			for (int l = 0; l < _listPass.Count; l++)
			{
				_listPass.get_Item(l).color = CommonColor.C_Talent_Inactive;
			}
			GLMisc.SetActive(uiObj_canActive, in_enable: false);
		}
		return false;
	}

	public void RefreshSelect(bool enabled)
	{
		GLMisc.SetActive(uiObj_select, enabled);
	}

	public bool Contains(TalentNode nodeData)
	{
		bool result = false;
		if (nodeData != null && _talents != null)
		{
			for (int i = 0; i < _talents.Count; i++)
			{
				if (_talents.get_Item(i) == nodeData)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private void SetPass()
	{
		if (_talents == null || _talents.Count == 0)
		{
			return;
		}
		TalentNode talentNode = _talents.get_Item(0);
		if (talentNode == null)
		{
			return;
		}
		if (talentNode.Parents.Count == 0)
		{
			UI2DSprite uI2DSprite = DrawPass(null);
			if (uI2DSprite != null)
			{
				_listPass.Add(uI2DSprite);
			}
			return;
		}
		for (int i = 0; i < talentNode.Parents.Count; i++)
		{
			TalentNode talentNode2 = talentNode.Parents.get_Item(i);
			if (talentNode2 == null)
			{
				continue;
			}
			UIComponent_talent talentNode3 = _owner.GetTalentNode(talentNode2);
			if (!(talentNode3 == null))
			{
				UI2DSprite uI2DSprite2 = DrawPass(talentNode3.gameObject.transform);
				if (uI2DSprite2 != null)
				{
					_listPass.Add(uI2DSprite2);
				}
			}
		}
	}

	public void PlayOpenAnim()
	{
		_animation?.Play("UIComponent_talent_Open");
	}

	private List<TalentNode> SortTalents()
	{
		if (_talents == null || _talents.Count == 0)
		{
			return null;
		}
		List<TalentNode> list = new List<TalentNode>();
		for (int i = 0; i < _talents.Count; i++)
		{
			List<TalentNode> parents = _talents.get_Item(i).Parents;
			int num = 0;
			if (num < parents.Count)
			{
				int num2 = list.IndexOf(parents.get_Item(num));
				if (num2 == -1)
				{
					list.Insert(0, _talents.get_Item(i));
				}
				else if (num2 == list.Count - 1)
				{
					list.Add(_talents.get_Item(i));
				}
				else
				{
					list.Insert(num2 + 1, _talents.get_Item(i));
				}
			}
		}
		return list;
	}

	private UI2DSprite DrawPass(Transform target)
	{
		UI2DSprite uI2DSprite = null;
		float num;
		float num2;
		if (target != null)
		{
			num = Vector3.Distance(base.gameObject.transform.localPosition, target.localPosition);
			num -= (float)BIG_NODE_WIDTH;
			num2 = Vector3.SignedAngle(Vector3.right, target.localPosition - base.gameObject.transform.localPosition, Vector3.forward);
			num2 -= base.gameObject.transform.localEulerAngles.z;
			num -= (float)BIG_NODE_WIDTH;
		}
		else
		{
			num = Vector3.Distance(base.gameObject.transform.localPosition, _owner.uiSprite_center.gameObject.transform.localPosition);
			num -= (float)CENTER_NODE_WIDTH;
			num2 = Vector3.SignedAngle(Vector3.right, _owner.uiSprite_center.gameObject.transform.localPosition - base.gameObject.transform.localPosition, Vector3.forward);
			num2 -= base.gameObject.transform.localEulerAngles.z;
			num -= (float)BIG_NODE_WIDTH;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(uiSprite_pass.gameObject, transform);
		if (gameObject != null)
		{
			uI2DSprite = gameObject.GetComponent<UI2DSprite>();
			if (uI2DSprite != null)
			{
				uI2DSprite.width = (int)num;
				Vector3 localEulerAngles = gameObject.transform.localEulerAngles;
				localEulerAngles.z = num2;
				gameObject.transform.localEulerAngles = localEulerAngles;
				Vector3 localPosition = gameObject.transform.localPosition;
				float f = num2 * MathF.PI / 180f;
				localPosition.x = (float)BIG_NODE_WIDTH * Mathf.Cos(f);
				localPosition.y = (float)BIG_NODE_WIDTH * Mathf.Sin(f);
				gameObject.transform.localPosition = localPosition;
			}
		}
		if (uI2DSprite != null)
		{
			if (Current.Active)
			{
				uI2DSprite.color = CommonColor.C_Talent_Active;
			}
			else if (Current.Learnable)
			{
				uI2DSprite.color = CommonColor.C_Talent_Activable;
			}
			else
			{
				uI2DSprite.color = CommonColor.C_Talent_Inactive;
			}
		}
		return uI2DSprite;
	}
}
