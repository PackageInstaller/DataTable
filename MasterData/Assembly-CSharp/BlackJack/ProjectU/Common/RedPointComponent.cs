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
		private bool _0024NwA;

		public new RedPointSystem.E_UIList Value
		{
			get
			{
				if (!_0024NwA)
				{
					_0024Epb();
					_0024NwA = true;
				}
				return m_EnumValue;
			}
		}

		private void _0024Epb()
		{
			m_EnumValue = (RedPointSystem.E_UIList)Enum.Parse(typeof(RedPointSystem.E_UIList), m_EnumValueAsString, ignoreCase: true);
		}

		public bool _0024fpb(RedPointSystem.E_UIList _1)
		{
			if (_0024NwA && m_EnumValue == _1)
			{
				return false;
			}
			m_EnumValue = _1;
			m_EnumValueAsString = _1.ToString();
			_0024NwA = true;
			return true;
		}
	}

	[SerializeField]
	private EUIEnumClass CEUI;

	[Header("此属性用于运行时显示，编辑无效")]
	public string msTreeNodeName = "";

	public bool mbRefreshOnStart = true;

	public List<string> mDynamicParams = new List<string>();

	private int _0024MwA = int.MinValue;

	private int _0024nwA = int.MinValue;

	public Image mRedpoint;

	public GameObject mRedPointNode;

	public bool mShowRedpointNum;

	public Text mRedpointNumText;

	public bool Activated => Singleton<RedPointSystem>.Instance._0024mpb(msTreeNodeName) > 0;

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
			Singleton<RedPointSystem>.Instance._0024kpb(msTreeNodeName, OnNotifyChangeNum);
		}
		msTreeNodeName = "";
		if (mbRefreshOnStart)
		{
			_0024cpb();
		}
	}

	private void OnDestroy()
	{
		Singleton<RedPointSystem>.Instance._0024kpb(msTreeNodeName, OnNotifyChangeNum);
	}

	protected virtual void OnNotifyChangeNum(RedPointNode _1)
	{
		if (mRedpoint != null)
		{
			mRedpoint.SetActiveSafely(_1.PointNum > 0);
		}
		if (mRedpointNumText != null && mShowRedpointNum)
		{
			mRedpointNumText.text = _1.PointNum.ToString();
		}
		if (mRedPointNode != null)
		{
			mRedPointNode.SetActiveSafely(_1.PointNum > 0);
		}
	}

	public void _0024cpb()
	{
		_0024epb();
		RefreshUI();
	}

	public void _0024Cpb(RedPointSystem.E_UIList _1)
	{
		if (CEUI == null)
		{
			CEUI = new EUIEnumClass();
		}
		if (CEUI._0024fpb(_1))
		{
			if (!string.IsNullOrEmpty(msTreeNodeName))
			{
				Singleton<RedPointSystem>.Instance._0024kpb(msTreeNodeName, OnNotifyChangeNum);
			}
			msTreeNodeName = "";
			mDynamicParams.Clear();
			_0024MwA = int.MinValue;
			_0024nwA = int.MinValue;
		}
	}

	protected virtual void RefreshUI()
	{
		int num = Singleton<RedPointSystem>.Instance._0024mpb(msTreeNodeName);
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
	public void _0024dpb(int _1, string _1, bool _1 = true)
	{
		if (_1 >= mDynamicParams.Count)
		{
			for (int num = _1 + 1 - mDynamicParams.Count; num > 0; num--)
			{
				mDynamicParams.Add("");
			}
		}
		mDynamicParams.set_Item(_1, _1);
		if (_1)
		{
			_0024epb();
		}
	}

	public void _0024Dpb(int _1, int _1, bool _1 = true)
	{
		if (_1 >= 2)
		{
			Debug.LogError("RedPointComponent just surpport max 2");
			return;
		}
		if (_1 == 0)
		{
			_0024MwA = _1;
		}
		else
		{
			_0024nwA = _1;
		}
		if (_1)
		{
			_0024epb();
		}
	}

	private bool _0024epb()
	{
		string text = msTreeNodeName;
		if (Singleton<RedPointSystem>.Instance._0024Qpb(CEUI.Value))
		{
			if (mDynamicParams.Count > 0)
			{
				string format = Singleton<RedPointSystem>.Instance._0024opb(CEUI.Value);
				object[] args = mDynamicParams.ToArray();
				text = string.Format(format, args);
			}
			else if (_0024MwA != int.MinValue && _0024nwA == int.MinValue)
			{
				text = Singleton<RedPointSystem>.Instance._0024Opb(CEUI.Value, _0024MwA);
			}
			else if (_0024MwA != int.MinValue && _0024nwA != int.MinValue)
			{
				text = Singleton<RedPointSystem>.Instance._0024ppb(CEUI.Value, _0024MwA, _0024nwA);
			}
		}
		else
		{
			text = Singleton<RedPointSystem>.Instance._0024opb(CEUI.Value);
		}
		bool flag = text != msTreeNodeName;
		if (flag)
		{
			Singleton<RedPointSystem>.Instance._0024kpb(msTreeNodeName, OnNotifyChangeNum);
			if (Singleton<RedPointSystem>.Instance._0024Qpb(CEUI.Value))
			{
				Singleton<RedPointSystem>.Instance._0024Rpb(text);
			}
			Singleton<RedPointSystem>.Instance._0024Jpb(text, OnNotifyChangeNum);
		}
		msTreeNodeName = text;
		return flag;
	}
}
