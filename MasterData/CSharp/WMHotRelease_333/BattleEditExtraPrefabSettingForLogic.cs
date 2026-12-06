using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditExtraPrefabSettingForLogic : HotBehaviour
{
	public Text title;

	public InputField hpInput;

	public InputField attackInput;

	public Toggle openHpToggle;

	public Toggle openAttackToggle;

	public GameObject HpGo;

	public GameObject attackGo;

	public Dropdown selectUnitForces;

	public GameObject unitDecorationContents;

	public GameObject notUnitDecorationContents;

	private BattleEditMapPointExtraGD _extraGD;

	private BattleEditExtraGDTag _extraTagGo;

	private Color _originColor;

	private List<string> _forces;

	private int _selectForcesIndex;

	public BattleEditMapPointExtraGD extraGD
	{
		[CompilerGenerated]
		get
		{
			return _extraGD;
		}
	}

	public void Load(BattleEditMapPointExtraGD extra, BattleEditExtraGDTag tagGO)
	{
		gameObject.SetActive(value: true);
		_extraGD = extra;
		_extraTagGo = tagGO;
		SetColor();
		RefreshUI();
	}

	public void Hide()
	{
		_extraTagGo.LoseFoces();
		ClearColor();
		gameObject.SetActive(value: false);
	}

	private void RefreshUI()
	{
		title.text = _extraGD.data.path.Replace("decoration/", string.Empty);
		if (_extraGD.data.isLogicDecoration)
		{
			unitDecorationContents.SetActive(value: true);
			notUnitDecorationContents.SetActive(value: false);
			openHpToggle.isOn = _extraGD.data.openHp;
			HpGo.SetActive(openHpToggle.isOn);
			hpInput.text = _extraGD.data.hp.ToString();
			openAttackToggle.isOn = _extraGD.data.openAttack;
			attackGo.SetActive(openAttackToggle.isOn);
			attackInput.text = _extraGD.data.attack.ToString();
			RefreshSelectForces();
		}
		else
		{
			unitDecorationContents.SetActive(value: false);
			notUnitDecorationContents.SetActive(value: true);
		}
	}

	private void SetColor()
	{
		Renderer componentInChildren = _extraGD.gameObject.GetComponentInChildren<MeshRenderer>();
		if (componentInChildren == null)
		{
			componentInChildren = _extraGD.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
			if (componentInChildren == null)
			{
				Debug.LogError("3error,没有找到renderer " + _extraGD.data.path);
				return;
			}
		}
		if (componentInChildren.material.HasProperty("_Color"))
		{
			_originColor = componentInChildren.material.color;
			if (_originColor.a == 0f)
			{
				componentInChildren.material.color = new Color(0f, 1f, 0f, 0.2f);
			}
			else
			{
				componentInChildren.material.color = Color.cyan;
			}
		}
	}

	private void ClearColor()
	{
		if (_extraGD == null || !(_extraGD.gameObject != null))
		{
			return;
		}
		Renderer componentInChildren = _extraGD.gameObject.GetComponentInChildren<MeshRenderer>();
		if (componentInChildren == null)
		{
			componentInChildren = _extraGD.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
			if (componentInChildren == null)
			{
				Debug.LogError("4error,没有找到renderer " + _extraGD.data.path);
				return;
			}
		}
		if (componentInChildren.material.HasProperty("_Color"))
		{
			componentInChildren.material.color = _originColor;
		}
	}

	private void OnEnable()
	{
		selectUnitForces.onValueChanged.AddListener(OnSelectForces);
		openHpToggle.onValueChanged.AddListener((bool check) =>
		{
			_extraGD.data.openHp = check;
			HpGo.SetActive(check);
		});
		openAttackToggle.onValueChanged.AddListener((bool check) =>
		{
			_extraGD.data.openAttack = check;
			attackGo.SetActive(check);
		});
		hpInput.onEndEdit.AddListener((string str) =>
		{
			_extraGD.data.hp = int.Parse(str);
		});
		attackInput.onEndEdit.AddListener((string str) =>
		{
			_extraGD.data.attack = int.Parse(str);
		});
	}

	private void OnDisable()
	{
		selectUnitForces.onValueChanged.RemoveListener(OnSelectForces);
		openHpToggle.onValueChanged.RemoveAllListeners();
		openAttackToggle.onValueChanged.RemoveAllListeners();
		hpInput.onEndEdit.RemoveAllListeners();
		attackInput.onEndEdit.RemoveAllListeners();
	}

	private void RefreshSelectForces()
	{
		selectUnitForces.ClearOptions();
		if (_forces == null)
		{
			_forces = new List<string>();
			foreach (UnitForces value in Enum.GetValues(typeof(UnitForces)))
			{
				_forces.Add(value.ToString());
			}
		}
		selectUnitForces.AddOptions(_forces);
		selectUnitForces.value = _forces.IndexOf(_extraGD.data.unitForces.ToString());
	}

	private void OnSelectForces(int index)
	{
		_selectForcesIndex = index;
		_extraGD.data.unitForces = (UnitForces)Enum.Parse(typeof(UnitForces), _forces.get_Item(index));
	}

	private void OnClickSwitch()
	{
		_extraTagGo.CheckCurExtraGDTag();
	}
}
