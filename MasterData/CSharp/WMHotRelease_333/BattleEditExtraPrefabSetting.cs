using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditExtraPrefabSetting : HotBehaviour
{
	public Text title;

	public InputField xOffsetTxt;

	public InputField yOffsetTxt;

	public InputField zOffsetTxt;

	public InputField yRotation;

	public InputField inputScale;

	public InputField inputHeightLevel;

	public Toggle toggleMirror;

	private BattleEditMapPointExtraGD _extraGD;

	private BattleEditExtraGDTag _extraTagGo;

	private Color _originColor;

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
		if (_extraTagGo != null)
		{
			_extraTagGo.LoseFoces();
		}
		ClearColor();
		gameObject.SetActive(value: false);
	}

	private void RefreshUI()
	{
		title.text = _extraGD.data.path.Replace("decoration/", string.Empty);
		xOffsetTxt.text = _extraGD.data.position.x.ToString();
		yOffsetTxt.text = _extraGD.data.position.y.ToString();
		zOffsetTxt.text = _extraGD.data.position.z.ToString();
		yRotation.text = _extraGD.data.yRotateOffset.ToString();
		inputScale.text = _extraGD.data.scale.ToString();
		toggleMirror.isOn = _extraGD.data.isMirror;
		inputHeightLevel.text = _extraGD.data.heightLevel.ToString();
	}

	private void SetColor()
	{
		Renderer componentInChildren = _extraGD.gameObject.GetComponentInChildren<MeshRenderer>();
		if (componentInChildren == null)
		{
			componentInChildren = _extraGD.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
			if (componentInChildren == null)
			{
				Debug.LogError("1error,没有找到renderer " + _extraGD.data.path);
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
				Debug.LogError("2error,没有找到renderer " + _extraGD.data.path);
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
		xOffsetTxt.onEndEdit.AddListener(OnPosInputXChanged);
		yOffsetTxt.onEndEdit.AddListener(OnPosInputYChanged);
		zOffsetTxt.onEndEdit.AddListener(OnPosInputZChanged);
		yRotation.onEndEdit.AddListener(OnRotationInputYChanged);
		inputScale.onEndEdit.AddListener(OnScaleInputChanged);
		inputHeightLevel.onEndEdit.AddListener(OnHeightLevelChanged);
		toggleMirror.onValueChanged.AddListener(OnMirror);
	}

	private void OnDisable()
	{
		xOffsetTxt.onEndEdit.RemoveListener(OnPosInputXChanged);
		yOffsetTxt.onEndEdit.RemoveListener(OnPosInputYChanged);
		zOffsetTxt.onEndEdit.RemoveListener(OnPosInputZChanged);
		yRotation.onEndEdit.RemoveListener(OnRotationInputYChanged);
		inputScale.onEndEdit.RemoveListener(OnScaleInputChanged);
		inputHeightLevel.onEndEdit.RemoveListener(OnHeightLevelChanged);
		toggleMirror.onValueChanged.RemoveListener(OnMirror);
	}

	private void RefreshView()
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_extraGD.data.gridPos);
		Vector3 vector = MapGridLayout.inst.ToWorldPos(_extraGD.data.gridPos);
		vector.y = _extraGD.data.baseHeight + _extraGD.data.heightOffset;
		Transform transform = _extraGD.gameObject.transform;
		transform.position = _extraGD.data.position + vector;
		transform.localEulerAngles = new Vector3(0f, (float)(_extraGD.data.yRotate * 90) + _extraGD.data.yRotateOffset, 0f);
		Vector3 localScale = _extraGD.data.scale * Vector3.one;
		if (_extraGD.data.isMirror)
		{
			localScale.x *= -1f;
		}
		transform.localScale = localScale;
	}

	private void OnPosInputXChanged(string input)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		_extraGD.data.position.x = float.Parse(input);
		RefreshView();
	}

	private void OnPosInputYChanged(string input)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		_extraGD.data.position.y = float.Parse(input);
		RefreshView();
	}

	private void OnPosInputZChanged(string input)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		_extraGD.data.position.z = float.Parse(input);
		RefreshView();
	}

	private void OnScaleInputChanged(string input)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		_extraGD.data.scale = float.Parse(input);
		RefreshView();
	}

	private void OnRotationInputYChanged(string input)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		_extraGD.data.yRotateOffset = float.Parse(input);
		RefreshView();
	}

	public void OnClickRotation()
	{
		BattleEditScene.inst.MarkBeforeEdit();
		_extraGD.data.yRotate++;
		_extraGD.data.yRotate %= 4;
		RefreshView();
	}

	private void OnMirror(bool mirror)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		_extraGD.data.isMirror = mirror;
		RefreshView();
	}

	private void OnHeightLevelChanged(string input)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		int heightLevel = int.Parse(input);
		_extraGD.data.heightLevel = heightLevel;
		RefreshView();
	}

	public void AddHeightLevel()
	{
		BattleEditScene.inst.MarkBeforeEdit();
		int num = ++_extraGD.data.heightLevel;
		inputHeightLevel.text = num.ToString();
		OnHeightLevelChanged(inputHeightLevel.text);
	}

	public void SubHeightLevel()
	{
		BattleEditScene.inst.MarkBeforeEdit();
		int num = --_extraGD.data.heightLevel;
		inputHeightLevel.text = num.ToString();
		OnHeightLevelChanged(inputHeightLevel.text);
	}
}
