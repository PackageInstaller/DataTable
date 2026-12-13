using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

public class ColorWeaknessComp : MonoBehaviour
{
	public bool mbAutoChange;

	private Image m_sprite;

	private EventManager m_eventManager;

	private static string m_sWeaknessStr = "_ColorWeakness";

	private Sprite m_lastSprite;

	private void Awake()
	{
		GetSprite();
		m_eventManager = Singleton<EventManager>.Instance;
		m_eventManager._0024MNb(EventID.ColorWeakness_Change, OnWeakModeChange);
	}

	private void OnEnable()
	{
		if (mbAutoChange)
		{
			ChangeSprite();
		}
	}

	private void OnDestroy()
	{
		if (m_eventManager != null)
		{
			m_eventManager._0024pNb(EventID.ColorWeakness_Change, OnWeakModeChange);
		}
	}

	private void OnWeakModeChange()
	{
		m_lastSprite = null;
		ChangeSprite();
	}

	private void GetSprite()
	{
		if (!(m_sprite != null))
		{
			m_sprite = GetComponent<Image>();
		}
	}

	public void ChangeSprite()
	{
		GetSprite();
		if (m_sprite == null || m_sprite.sprite == null || m_lastSprite == m_sprite.sprite)
		{
			return;
		}
		if (LocalConfig.Instance.Data.GetColorWeakness())
		{
			string text = m_sprite.sprite.name;
			ConfigDataColorWeakInfo weakInfo = GetWeakInfo(text);
			bool flag = false;
			if (weakInfo != null)
			{
				string value = text + m_sWeaknessStr;
				StringBuilder stringBuilder = new StringBuilder(100);
				stringBuilder.Append(weakInfo.SuperPath).Append(value).Append(".png@")
					.Append(value);
				Sprite sprite = AssetUtility.GetSprite(stringBuilder.ToString());
				if (sprite != null)
				{
					m_sprite.overrideSprite = sprite;
					flag = true;
				}
			}
			if (!flag)
			{
				m_sprite.overrideSprite = null;
			}
		}
		else
		{
			m_sprite.overrideSprite = null;
		}
		m_lastSprite = m_sprite.sprite;
	}

	private ConfigDataColorWeakInfo GetWeakInfo(string _1)
	{
		foreach (KeyValuePair<int, ConfigDataColorWeakInfo> item in ConfigDataLoader.Instance.GetAllConfigDataColorWeakInfo())
		{
			if (item.Value.IconName.Equals(_1))
			{
				return item.Value;
			}
		}
		return null;
	}
}
