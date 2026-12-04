using System;
using System.Collections.Generic;
using CSnap.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BlipObject : AbstracBlipObject
{
	private List<Transform> IconList = new List<Transform>();

	private List<CanvasGroup> m_CanvasGroupList = new List<CanvasGroup>();

	private HashSet<int> frequentUsedCanvasGroupIndex = new HashSet<int>();

	private Dictionary<int, Sprite> m_SpriteDic = new Dictionary<int, Sprite>();

	private UITextMeshPro m_textTeamNum;

	private List<Image> m_ImageList = new List<Image>();

	private Image m_PlayerNumberImage;

	private TMP_Text m_PlayerCTNameText;

	private TMP_Text m_PlayerTNameText;

	private Image m_SoundImg;

	private Image m_DircImg;

	private Image m_AvatarIcon;

	private Image m_AvatarRing;

	private bool showName = true;

	private int mPlayerIndex;

	private string mPlayerName = "";

	private int m_CurShowPlayerType = -1;

	private uint m_CurShowRoleBaseId;

	protected void Awake()
	{
		UICanvasGroup = GetComponent<CanvasGroup>();
		for (int i = 0; i < 13; i++)
		{
			PLAYER_ICON_INDICES pLAYER_ICON_INDICES = (PLAYER_ICON_INDICES)i;
			Transform transform;
			if (RadarDefine.iconTypeToObj.ContainsKey(pLAYER_ICON_INDICES))
			{
				transform = base.transform.Find(RadarDefine.iconTypeToObj.get_Item(pLAYER_ICON_INDICES));
				frequentUsedCanvasGroupIndex.Add(i);
			}
			else
			{
				if (pLAYER_ICON_INDICES == PLAYER_ICON_INDICES.PI_DIRECTION_INDICATOR || pLAYER_ICON_INDICES == PLAYER_ICON_INDICES.PI_CT_NAME || pLAYER_ICON_INDICES == PLAYER_ICON_INDICES.PI_T_NAME)
				{
					frequentUsedCanvasGroupIndex.Add(i);
				}
				transform = base.transform.Find(Enum.GetValues(typeof(PLAYER_ICON_INDICES)).GetValue(i).ToString());
				m_ImageList.Add(null);
			}
			IconList.Add(transform);
			CanvasGroup component = transform.GetComponent<CanvasGroup>();
			if (frequentUsedCanvasGroupIndex.Contains(i))
			{
				transform.gameObject.SetActive(value: true);
				component.alpha = 0f;
			}
			else
			{
				transform.gameObject.SetActive(value: false);
				component.alpha = 1f;
			}
			m_CanvasGroupList.Add(component);
		}
		m_textTeamNum = IconList.get_Item(0).GetComponentInChildren<UITextMeshPro>();
		m_PlayerCTNameText = IconList.get_Item(3).GetComponentInChildren<TMP_Text>();
		m_PlayerTNameText = IconList.get_Item(4).GetComponentInChildren<TMP_Text>();
		m_DircImg = IconList.get_Item(9).GetComponent<Image>();
		m_AvatarIcon = IconList.get_Item(2).Find("View/AvatarHeadIcon").GetComponent<Image>();
		m_AvatarRing = IconList.get_Item(2).Find("View/AvatarRing").GetComponent<Image>();
		LoadAllSprite();
	}

	private void LoadAllSprite()
	{
		foreach (PLAYER_ICON_INDICES key in RadarDefine.spritePath.Keys)
		{
			string text = RadarDefine.spritePath.get_Item(key);
			SpriteProvider component = IconList.get_Item((int)key).GetComponent<SpriteProvider>();
			if (component != null)
			{
				Sprite firstSpriteByName = component.GetFirstSpriteByName(text);
				m_SpriteDic.Add((int)key, firstSpriteByName);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		SetAlpha(0f);
		mPlayerIndex = 0;
		mPlayerName = string.Empty;
		SetRotaion(Vector3.zero);
		SetPosition(Vector2.zero);
	}

	public override void SetVisibilityFlags(int newFlags)
	{
		newFlags &= 0x1FFF;
		int num = CurVisibilityFlags ^ newFlags;
		if (num > 0)
		{
			bool flag = newFlags != 0;
			if (CurVisibilityFlags != 0 != flag)
			{
				SetVisible(flag);
			}
			List<CanvasGroup> canvasGroupList = m_CanvasGroupList;
			int num2 = -1;
			int num3 = -1;
			int num4 = 0;
			while (num4 < 13 && num != 0)
			{
				bool flag2 = frequentUsedCanvasGroupIndex.Contains(num4);
				if ((num & 1) != 0 && canvasGroupList.get_Item(num4) != null)
				{
					if (!m_SpriteDic.ContainsKey(num4))
					{
						if ((newFlags & (1 << num4)) != 0)
						{
							if (flag2)
							{
								canvasGroupList.get_Item(num4).alpha = 1f;
							}
							else
							{
								canvasGroupList.get_Item(num4).gameObject.SetActive(value: true);
							}
						}
						else if (flag2)
						{
							canvasGroupList.get_Item(num4).alpha = 0f;
						}
						else
						{
							canvasGroupList.get_Item(num4).gameObject.SetActive(value: false);
						}
					}
					else if ((newFlags & (1 << num4)) != 0)
					{
						num2 = num4;
					}
					else
					{
						num3 = num4;
					}
				}
				num4++;
				num >>= 1;
			}
			if (num2 != -1)
			{
				PLAYER_ICON_INDICES pLAYER_ICON_INDICES = (PLAYER_ICON_INDICES)num2;
				if (m_ImageList.get_Item(num2) != null)
				{
					Color color = Color.white;
					int num5 = Mathf.Clamp(mPlayerIndex, 0, UIUtils.s_ARY_UI_PLAYER_COLOR.Length - 1);
					if (pLAYER_ICON_INDICES != PLAYER_ICON_INDICES.PI_ENEMY || pLAYER_ICON_INDICES != PLAYER_ICON_INDICES.PI_ENEMY)
					{
						ColorUtility.TryParseHtmlString(UIUtils.s_ARY_UI_PLAYER_COLOR[num5], out color);
					}
					else
					{
						color = Color.red;
					}
					m_ImageList.get_Item(num2).color = color;
					canvasGroupList.get_Item(num2).alpha = 1f;
					m_ImageList.get_Item(num2).sprite = m_SpriteDic.get_Item(num2);
				}
			}
			else if (num3 != -1)
			{
				canvasGroupList.get_Item(num3).alpha = 0f;
			}
		}
		CurVisibilityFlags = newFlags;
	}

	public override void SetRotaion(Vector3 angle)
	{
		Quaternion localRotation = Quaternion.Euler(angle);
		Quaternion localRotation2 = Quaternion.Euler(new Vector3(0f, 0f, 0f - angle.z));
		base.transform.localRotation = localRotation;
		Transform transform = IconList.get_Item(2);
		if ((bool)transform)
		{
			transform.localRotation = localRotation2;
		}
		transform = IconList.get_Item(1);
		if ((bool)transform)
		{
			transform.localRotation = localRotation2;
		}
	}

	public virtual void SetPlayerIndex(int value)
	{
		m_textTeamNum.text = IntToStringCache.ToStringCached(value);
		mPlayerIndex = value - 1;
	}

	public virtual void SetPlayerName(string name)
	{
		if (showName)
		{
			if (null != m_PlayerCTNameText)
			{
				m_PlayerCTNameText.text = name;
			}
			if (null != m_PlayerTNameText)
			{
				m_PlayerTNameText.text = name;
			}
		}
	}

	public override void UpdateComplexElem(BlipElement playData)
	{
		SetAvatar(playData.RoleId);
		SetAvatarRing(playData);
	}

	public void SetAvatarRing(BlipElement playData)
	{
		if (m_CurShowPlayerType != playData.PlayerType && !(m_AvatarRing == null))
		{
			Color color;
			if (playData.IsLocalPlayer)
			{
				color = UIUtils.Color_b5ff47;
			}
			else
			{
				color = ((!playData.IsOnLocalTeam) ? ((Color)UIUtils.Color_ff6f6f) : ((Color)UIUtils.Color_00ffd9));
			}
			m_AvatarRing.color = color;
		}
	}

	public virtual void SetAvatar(uint roleBaseId)
	{
		if (m_CurShowRoleBaseId == roleBaseId || m_AvatarIcon == null)
		{
			return;
		}
		m_CurShowRoleBaseId = roleBaseId;
		if (roleBaseId != 0)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get((int)roleBaseId);
			if (roleBaseConfig != null)
			{
				UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).CircleIcon, m_AvatarIcon);
			}
		}
	}
}
