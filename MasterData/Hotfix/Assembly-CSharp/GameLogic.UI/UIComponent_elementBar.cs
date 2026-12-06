using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_elementBar : UIComponentBase, ISceneComponent
{
	public static readonly string ELEMENT_BUFFS_ICON = "ElementBuff";

	public static readonly string ELEMENT_STATE = "ElementState";

	public static readonly string[] ELEMENT_BUFFS_TYPE = new string[4] { "Burning", "Shocking", "Cold", "Resonance" };

	public static readonly string[] ELEMENT_KEEP_BUFFS_TYPE = new string[4] { "KeepElementState_Burning", "KeepElementState_Shocking", "KeepElementState_Cold", "KeepElementState_Resonance" };

	public static readonly string ANIM_GENERATE = "UI_ElementState";

	public static readonly string ANIM_MERGE = "UI_ElementReaction";

	public UIWidget uiWidget_bar;

	public UI2DSprite[] arrSprite_element = new UI2DSprite[2];

	public UI2DSprite[] arrSprite_elementBg = new UI2DSprite[2];

	public Material[] arrMat_element = new Material[4];

	public Animation anim;

	private bool _inited;

	private bool _merging;

	private List<Action> _finish = new List<Action>();

	private DCombater _dc;

	private bool _inEnhance;

	public Transform BindPoint { get; set; }

	public Transform Transform { get; set; }

	public List<UIWidget> Widgets { get; set; }

	public List<int> BaseDepth { get; set; }

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ChangeAvatar>(CallBack_ResetBindPoint);
		((ISceneComponent)this).AwakeComponent(gameObject);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ChangeAvatar>(CallBack_ResetBindPoint);
		_dc = null;
		((ISceneComponent)this).ClearComponent();
	}

	public override void Update()
	{
		base.Update();
		if (!_merging)
		{
			for (int i = 0; i < _finish.Count; i++)
			{
				_finish.get_Item(i)?.Invoke();
			}
			_finish.Clear();
		}
	}

	public override void Reset()
	{
		for (int i = 0; i < arrSprite_element.Length; i++)
		{
			if (arrSprite_element[i] != null)
			{
				arrSprite_element[i].sprite2D = null;
				arrSprite_elementBg[i].sprite2D = null;
			}
		}
		RefreshElement0(null);
		_inited = false;
		_merging = false;
		_finish.Clear();
		_dc = null;
		_inEnhance = false;
		BindPoint = null;
		anim.Rewind();
	}

	public void Init(DCombater dcombater)
	{
		if (dcombater == null || !dcombater.Alive)
		{
			return;
		}
		if (!_inited || _dc != dcombater)
		{
			_dc = dcombater;
			BindPoint = _dc.BindChar.ActiveModel["v_hud"];
			Singleton<UIPanelDepthManager>.Get().SignIn(CombatUIType.Element, this);
			if (dcombater.InManual && !_inited)
			{
				uiWidget_bar.alpha = 0f;
			}
			for (int i = 0; i < arrSprite_element.Length; i++)
			{
				arrSprite_element[i].sprite2D = null;
				arrSprite_elementBg[i].sprite2D = null;
			}
			List<DCombatBuff> allBuffs = _dc.GetAllBuffs(null);
			for (int j = 0; j < allBuffs.Count; j++)
			{
				ElementStart(_dc, allBuffs.get_Item(j));
				Singleton<SignalManager>.Get().Find<Signal_Combat__CheckInitBuff>()?.Invoke(_dc, allBuffs.get_Item(j).ID, allBuffs.get_Item(j).Data);
			}
			_inited = true;
		}
		if (!dcombater.InManual)
		{
			uiWidget_bar.alpha = ((!dcombater.Cloaking) ? 1 : 0);
		}
	}

	public void UpdateInfo(DCombater dcombater)
	{
		if (dcombater != null && !(dcombater.BindChar == null) && !(dcombater.BindChar.ActiveModel == null))
		{
			if (_dc != dcombater)
			{
				Init(dcombater);
			}
			else if (!dcombater.InManual)
			{
				uiWidget_bar.alpha = ((!dcombater.Cloaking) ? 1 : 0);
			}
		}
	}

	public void ElementStart(DCombater dc, DCombatBuff buff)
	{
		if (_dc == null || _dc != dc || buff == null)
		{
			return;
		}
		string[] array = buff.Data.buffAlias.Split('|');
		if (!array.ArrayContains(ELEMENT_STATE))
		{
			return;
		}
		string element = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < ELEMENT_BUFFS_TYPE.Length; j++)
			{
				if (ELEMENT_BUFFS_TYPE[j] == array[i])
				{
					element = array[i];
					break;
				}
			}
			if (!string.IsNullOrEmpty(element))
			{
				break;
			}
		}
		if (string.IsNullOrEmpty(element))
		{
			return;
		}
		_finish.Add(() =>
		{
			if (uiWidget_bar != null)
			{
				uiWidget_bar.alpha = 1f;
			}
			RefreshElement0(element);
			if (anim != null)
			{
				anim.Play(ANIM_GENERATE);
			}
		});
	}

	public void ElementMerge(int ori, int aft)
	{
		if (_dc == null)
		{
			return;
		}
		GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(ori);
		GameData_Buff data2 = Singleton<DataHub>.Get().GetData<GameData_Buff>(aft);
		if (data == null || data2 == null)
		{
			return;
		}
		string[] array = data.buffAlias.Split('|');
		if (!array.ArrayContains(ELEMENT_STATE))
		{
			return;
		}
		uiWidget_bar.alpha = 1f;
		string elementOri = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (ELEMENT_BUFFS_TYPE.ArrayContains(array[i]))
			{
				elementOri = array[i];
				break;
			}
		}
		array = data2.buffAlias.Split('|');
		if (!array.ArrayContains(ELEMENT_STATE))
		{
			return;
		}
		string text = string.Empty;
		for (int j = 0; j < array.Length; j++)
		{
			if (ELEMENT_BUFFS_TYPE.ArrayContains(array[j]))
			{
				text = array[j];
				break;
			}
		}
		RefreshElement0(elementOri);
		arrSprite_element[1].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(ELEMENT_BUFFS_ICON + text);
		arrSprite_elementBg[1].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(ELEMENT_BUFFS_ICON + text);
		_merging = true;
		_inEnhance = elementOri == text;
		if (!(anim != null))
		{
			return;
		}
		anim.Play(ANIM_MERGE);
		GameTimer.Create(anim.GetAnimationDuration(ANIM_MERGE), null, () =>
		{
			if (_inEnhance || (_dc != null && _dc.HasBuffOfAlias("KeepElementState")))
			{
				_finish.Add(() =>
				{
					if (uiWidget_bar != null)
					{
						uiWidget_bar.alpha = 1f;
					}
					RefreshElement0(elementOri);
					arrSprite_element[1].sprite2D = null;
					arrSprite_elementBg[1].sprite2D = null;
					if (anim != null)
					{
						anim.Play(ANIM_GENERATE);
					}
				});
			}
			else
			{
				RefreshElement0(null);
				arrSprite_element[1].sprite2D = null;
				arrSprite_elementBg[1].sprite2D = null;
			}
			_merging = false;
		});
	}

	public void ElementFinish(GameData_Buff buffData)
	{
		string[] array = buffData.buffAlias.Split('|');
		if (!array.ArrayContains(ELEMENT_STATE))
		{
			return;
		}
		string value = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (ELEMENT_BUFFS_TYPE.ArrayContains(array[i]))
			{
				value = array[i];
				break;
			}
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		_finish.Add(() =>
		{
			for (int j = 0; j < arrSprite_element.Length; j++)
			{
				arrSprite_element[j].sprite2D = null;
				arrSprite_elementBg[j].sprite2D = null;
			}
			RefreshElement0(null);
		});
	}

	private void CallBack_ResetBindPoint(DCombater dc)
	{
		if (_dc != null && _dc == dc)
		{
			BindPoint = _dc.BindChar.ActiveModel["v_hud"];
		}
	}

	private void RefreshElement0(string buffElement)
	{
		if (_dc == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(buffElement))
		{
			if (uiWidget_bar != null)
			{
				uiWidget_bar.alpha = 0f;
			}
			if (arrSprite_element[0] != null && arrSprite_elementBg[0] != null)
			{
				arrSprite_element[0].sprite2D = null;
				arrSprite_elementBg[0].sprite2D = null;
				arrSprite_element[0].material = null;
				arrSprite_element[0].shader = Shader.Find("Unlit/Transparent Colored");
				arrSprite_elementBg[0].material = null;
				arrSprite_elementBg[0].shader = Shader.Find("Unlit/Transparent Colored");
			}
			return;
		}
		if (uiWidget_bar != null)
		{
			uiWidget_bar.alpha = ((!_dc.Cloaking) ? 1 : 0);
		}
		int num = 0;
		for (int i = 0; i < ELEMENT_KEEP_BUFFS_TYPE.Length; i++)
		{
			if (_dc.HasBuffOfAlias(ELEMENT_KEEP_BUFFS_TYPE[i]))
			{
				num = i;
				break;
			}
		}
		if (arrSprite_element[0] != null && arrSprite_elementBg[0] != null)
		{
			if (_dc.HasBuffOfAlias("KeepElementState") && ELEMENT_BUFFS_TYPE[num] == buffElement)
			{
				arrSprite_element[0].material = arrMat_element[num];
				arrSprite_elementBg[0].material = arrMat_element[num];
				return;
			}
			arrSprite_element[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(ELEMENT_BUFFS_ICON + buffElement);
			arrSprite_elementBg[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatHpBar.GetSprite(ELEMENT_BUFFS_ICON + buffElement);
			arrSprite_element[0].material = null;
			arrSprite_element[0].shader = Shader.Find("Unlit/Transparent Colored");
			arrSprite_elementBg[0].material = null;
			arrSprite_elementBg[0].shader = Shader.Find("Unlit/Transparent Colored");
		}
	}
}
