using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

public class ExText : Text, IUGUIEx
{
	[Label("静态文本（自动国际化）")]
	[SerializeField]
	private bool _isAutoI18N;

	[SerializeField]
	private long _guid;

	private bool _isTextSet;

	public override Material defaultMaterial
	{
		get
		{
			if (!(m_Material == null))
			{
				return base.defaultMaterial;
			}
			return UIGammaDefaultMaterial.Material;
		}
	}

	public long tid => _guid;

	public long guid => _guid;

	public bool isAutoI18N
	{
		get
		{
			return _isAutoI18N;
		}
		set
		{
			_isAutoI18N = value;
		}
	}

	public object dynamicData { get; set; }

	public override string text
	{
		get
		{
			return base.text;
		}
		set
		{
			if (isAutoI18N)
			{
				LogGame.LogError("自动国际化文本不能设置文本, gameObjectName = " + GetGameObjectPath(gameObject));
				return;
			}
			base.text = value;
			_isTextSet = true;
		}
	}

	private string GetGameObjectPath(GameObject obj)
	{
		string text = obj.name;
		Transform parent = obj.transform.parent;
		while (parent != null)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		return text;
	}

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}

	protected override void Awake()
	{
		base.Awake();
		if (isAutoI18N)
		{
			string text = UICoreHelper.getAutoI18NText(_guid, out var isAutoSetActivated);
			if (isAutoSetActivated)
			{
				base.text = text;
			}
		}
		else if (!string.IsNullOrEmpty(m_Text) && !_isTextSet)
		{
			m_Text = string.Empty;
		}
	}
}
