using System;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI.RewardToastUI;

public abstract class BaseToastView<D> : UIControllerBase, IToastView where D : IToastData
{
	public CommonUIStateController m_animStateCtrl;

	public D m_data;

	public string GameObjectName
	{
		get
		{
			return gameObject.name;
		}
		set
		{
			gameObject.name = value;
		}
	}

	public bool IsActiveSelf => gameObject.activeSelf;

	protected abstract string PathOfAnimStateCtrl { get; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitAnimStateCtrl();
	}

	private void InitAnimStateCtrl()
	{
		if (string.IsNullOrEmpty(PathOfAnimStateCtrl))
		{
			m_animStateCtrl = null;
			return;
		}
		string text = PathOfAnimStateCtrl;
		if (text.StartsWith("./"))
		{
			text = text.Substring(2);
		}
		Transform transform = base.transform.Find(text);
		if ((bool)transform)
		{
			m_animStateCtrl = transform.GetComponent<CommonUIStateController>();
		}
		else
		{
			m_animStateCtrl = null;
		}
	}

	public virtual void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (_1)
		{
			transform.SetAsLastSibling();
		}
	}

	public virtual void Inflate(IToastData _1)
	{
		m_data = (D)_1;
	}

	public virtual void Play(Action _1)
	{
	}
}
