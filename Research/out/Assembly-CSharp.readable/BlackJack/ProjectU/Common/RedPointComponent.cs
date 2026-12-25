using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Common;

public class RedPointComponent : MonoBehaviour
{
	[Serializable]
	public class EUIEnumClass : SerializableEnum<RedPointSystem.E_UIList>
	{
		private bool _0024cYA;

		public new RedPointSystem.E_UIList Value
		{
			get
			{
				if (!_0024cYA)
				{
					_0024PPb();
					_0024cYA = true;
				}
				return m_EnumValue;
			}
		}

		private void _0024PPb()
		{
			m_EnumValue = (RedPointSystem.E_UIList)Enum.Parse(typeof(RedPointSystem.E_UIList), m_EnumValueAsString, ignoreCase: true);
		}

		public bool _0024qPb(RedPointSystem.E_UIList p1)
		{
			if (_0024cYA && m_EnumValue == p1)
			{
				return false;
			}
			m_EnumValue = p1;
			m_EnumValueAsString = p1.ToString();
			_0024cYA = true;
			return true;
		}
	}

	[SerializeField]
	private EUIEnumClass CEUI;

	[Header("此属性用于运行时显示，编辑无效")]
	public string msTreeNodeName = "";

	public bool mbRefreshOnStart = true;

	public List<string> mDynamicParams = new List<string>();

	private int _0024bYA = int.MinValue;

	private int _0024BYA = int.MinValue;

	public Image mRedpoint;

	public GameObject mRedPointNode;

	public bool mShowRedpointNum;

	public Text mRedpointNumText;

	public bool Activated => Singleton<RedPointSystem>.Instance._0024xPb(msTreeNodeName) > 0;

	protected void Awake()
	{
		if (mRedpoint == null)
		{
			Transform transform = base.transform.Find("redpoint");
			if (transform == null)
			{
				transform = base.transform.Find("RedMark");
			}
			if (transform == null && base.transform.name == "RedPoint")
			{
				transform = base.transform;
			}
			if (transform != null)
			{
				mRedpoint = transform.GetComponent<Image>();
			}
		}
		if (mRedpointNumText == null && mRedpoint != null)
		{
			Transform transform2 = mRedpoint.transform.Find("Text");
			if ((bool)transform2)
			{
				mRedpointNumText = transform2.GetComponent<Text>();
			}
		}
		if (!string.IsNullOrEmpty(msTreeNodeName))
		{
			Singleton<RedPointSystem>.Instance._0024vPb(msTreeNodeName, OnNotifyChangeNum);
		}
		msTreeNodeName = "";
		if (mbRefreshOnStart)
		{
			_0024nPb();
		}
	}

	private void OnDestroy()
	{
		Singleton<RedPointSystem>.Instance._0024vPb(msTreeNodeName, OnNotifyChangeNum);
	}

	protected virtual void OnNotifyChangeNum(RedPointNode p1)
	{
		if (mRedpoint != null)
		{
			mRedpoint.SetActiveSafely(p1.PointNum > 0);
		}
		if (mRedpointNumText != null && mShowRedpointNum)
		{
			mRedpointNumText.text = p1.PointNum.ToString();
		}
		if (mRedPointNode != null)
		{
			mRedPointNode.SetActiveSafely(p1.PointNum > 0);
		}
	}

	public void _0024nPb()
	{
		_0024pPb();
		RefreshUI();
	}

	public void _0024NPb(RedPointSystem.E_UIList p1)
	{
		if (CEUI == null)
		{
			CEUI = new EUIEnumClass();
		}
		if (CEUI._0024qPb(p1))
		{
			if (!string.IsNullOrEmpty(msTreeNodeName))
			{
				Singleton<RedPointSystem>.Instance._0024vPb(msTreeNodeName, OnNotifyChangeNum);
			}
			msTreeNodeName = "";
			mDynamicParams.Clear();
			_0024bYA = int.MinValue;
			_0024BYA = int.MinValue;
		}
	}

	protected virtual void RefreshUI()
	{
		int num = Singleton<RedPointSystem>.Instance._0024xPb(msTreeNodeName);
		if (mRedpoint != null)
		{
			mRedpoint.SetActiveSafely(num > 0);
		}
		if (mRedpointNumText != null && mShowRedpointNum)
		{
			mRedpointNumText.text = num.ToString();
		}
		if (mRedPointNode != null)
		{
			mRedPointNode.SetActiveSafely(num > 0);
		}
	}

	[Obsolete("use SetParam(int idx, int param, bool updatecallback = true) if idx<=1")]
	public void _0024oPb(int p1, string p2, bool p3 = true)
	{
		if (p1 >= mDynamicParams.Count)
		{
			for (int num = p1 + 1 - mDynamicParams.Count; num > 0; num--)
			{
				mDynamicParams.Add("");
			}
		}
		mDynamicParams.set_Item(p1, p2);
		if (p3)
		{
			_0024pPb();
		}
	}

	public void _0024OPb(int p1, int p2, bool p3 = true)
	{
		if (p1 >= 2)
		{
			Debug.LogError("RedPointComponent just surpport max 2");
			return;
		}
		if (p1 == 0)
		{
			_0024bYA = p2;
		}
		else
		{
			_0024BYA = p2;
		}
		if (p3)
		{
			_0024pPb();
		}
	}

	private bool _0024pPb()
	{
		string text = msTreeNodeName;
		if (Singleton<RedPointSystem>.Instance._0024Bqb(CEUI.Value))
		{
			if (mDynamicParams.Count > 0)
			{
				string format = Singleton<RedPointSystem>.Instance._0024zPb(CEUI.Value);
				object[] args = mDynamicParams.ToArray();
				text = string.Format(format, args);
			}
			else if (_0024bYA != int.MinValue && _0024BYA == int.MinValue)
			{
				text = Singleton<RedPointSystem>.Instance._0024ZPb(CEUI.Value, _0024bYA);
			}
			else if (_0024bYA != int.MinValue && _0024BYA != int.MinValue)
			{
				text = Singleton<RedPointSystem>.Instance._0024aqb(CEUI.Value, _0024bYA, _0024BYA);
			}
		}
		else
		{
			text = Singleton<RedPointSystem>.Instance._0024zPb(CEUI.Value);
		}
		bool flag = text != msTreeNodeName;
		if (flag)
		{
			Singleton<RedPointSystem>.Instance._0024vPb(msTreeNodeName, OnNotifyChangeNum);
			if (Singleton<RedPointSystem>.Instance._0024Bqb(CEUI.Value))
			{
				Singleton<RedPointSystem>.Instance._0024Cqb(text);
			}
			Singleton<RedPointSystem>.Instance._0024UPb(text, OnNotifyChangeNum);
		}
		msTreeNodeName = text;
		return flag;
	}
}
