using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATFaBaoShowUIController : OPATPanelBaseUIController
{
	public Text m_info0;

	public Text m_info1;

	public Text m_info2;

	public Text m_info3;

	public Text m_timeText;

	protected override void OnInit()
	{
		base.OnInit();
		Transform transform = base.transform.Find("Layout/TextGroup1/Text");
		m_info0 = ((transform == null) ? null : transform.GetComponent<Text>());
		if (m_info0 == null)
		{
			transform = base.transform.Find("Layout/TextGroup1/BGPattern/Text");
			m_info0 = ((transform == null) ? null : transform.GetComponent<Text>());
		}
		transform = base.transform.Find("Layout/TextGroup2/Text");
		m_info1 = ((transform == null) ? null : transform.GetComponent<Text>());
		transform = base.transform.Find("Layout/TextGroup3/Text");
		m_info2 = ((transform == null) ? null : transform.GetComponent<Text>());
		transform = base.transform.Find("Layout/TextGroup4/Text");
		m_info3 = ((transform == null) ? null : transform.GetComponent<Text>());
		Transform transform2 = base.transform.Find("TextGroup/TimeText");
		if (null == transform2)
		{
			transform2 = base.transform.Find("TimeText");
		}
		if (null != transform2)
		{
			m_timeText = transform2.GetComponent<Text>();
		}
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		ConfigDataOperationalActivityExtension configDataOperationalActivityExtension = ConfigDataLoader.Instance.GetConfigDataOperationalActivityExtension(_1._0024ECe().ID);
		if (configDataOperationalActivityExtension != null)
		{
			string[] array = configDataOperationalActivityExtension.StrParam1.Split('|');
			int num = array.Length;
			SetTextValue(m_info0, (num > 0) ? array[0] : string.Empty);
			SetTextValue(m_info1, (num > 1) ? array[1] : string.Empty);
			SetTextValue(m_info2, (num > 2) ? array[2] : string.Empty);
			SetTextValue(m_info3, (num > 3) ? array[3] : string.Empty);
			if (m_timeText != null)
			{
				m_timeText.text = OperateActivityUIUtil.GetTimeStr(_1);
			}
		}
	}

	private void SetTextValue(Text _1, string _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(_1))
		{
			_1.transform.parent.SetActiveSafely(_1: false);
			return;
		}
		_1.transform.parent.SetActiveSafely(_1: true);
		try
		{
			StringTableId stringTableId = (StringTableId)Enum.Parse(typeof(StringTableId), _1);
			_1.text = ConfigDataUtils._0024KGb(stringTableId);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}
}
