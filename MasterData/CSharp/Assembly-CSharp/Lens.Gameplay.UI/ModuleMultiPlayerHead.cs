using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMultiPlayerHead : UIModule
{
	private readonly Dictionary<int, string> m_PosNames = new Dictionary<int, string>
	{
		{ 0, "1P" },
		{ 1, "2P" },
		{ 2, "3P" }
	};

	private const int m_SignRank_01 = 100;

	private const int m_SignRank_02 = 200;

	private int HeroId;

	private int ClothingId;

	private int m_Pos = -1;

	private ulong m_PlayerId;

	private ulong m_CachedIconPlayerId;

	private int m_CachedIconHeroId;

	private string m_CachedHeadUrl;

	private int m_MaxHp;

	private int m_MaxSp;

	private Texture2D m_Texture;

	private GameObject m_GoEmpty;

	private LButton m_BtnEmpty;

	private GameObject m_GoMember;

	private LImage m_ImgIconHero;

	private LImage m_ImgHp;

	private LImage m_ImgSp;

	private LTextMeshProUGUI m_TxtName;

	private LImage m_ImgSign;

	private LImage m_ImgPos;

	private LImage m_ImgState;

	private LTextMeshProUGUI m_TxtPos;

	private GameObject m_Sign_03;

	private GameObject m_Sign_02;

	private GameObject m_Sign_01;

	private List<GameObject> m_SignList = new List<GameObject>();

	public override void Created()
	{
		InitStaticUI();
	}

	public override void Destroy()
	{
		ClearStaticUI();
		m_CachedIconPlayerId = 0uL;
		m_CachedIconHeroId = 0;
		base.Destroy();
	}

	public void SetEmpty(bool value)
	{
		HeroId = 0;
		m_Pos = -1;
		SetEmptyVisible(value);
		SetMemberVisible(!value);
	}

	public int GetHeroId()
	{
		return HeroId;
	}

	public int GetPos()
	{
		return m_Pos;
	}

	public void Init(MultiPlayerHeadData data)
	{
		int heroId = HeroId;
		HeroId = data.HeroId;
		ClothingId = data.ClothingId;
		m_Pos = data.Pos;
		m_PlayerId = data.PlyaerId;
		SetName(data.Name);
		RefreshHeadIcon(data.HeroId, heroId);
		ChangeHp(data.Hp, data.MaxHp);
		ChangeSp(data.Sp, data.MaxSp);
		SetPosText(m_PosNames.get_Item(data.Pos));
		RefreshNetState(data.NetState);
		RefreshIsReady(data.AliveState == 2);
		SetSign(data.NetState);
	}

	public void ChangeHp(float newHp, float MaxHp)
	{
		m_MaxHp = (int)MaxHp;
		float hp = 1f;
		if (MaxHp != 0f)
		{
			hp = newHp / MaxHp;
		}
		SetHp(hp);
	}

	public void ChangeHp(float newHp)
	{
		ChangeHp(newHp, m_MaxHp);
	}

	public void ChangeSp(float newSp, float MaxSp)
	{
		m_MaxSp = (int)MaxSp;
		float sp = 1f;
		if (MaxSp != 0f)
		{
			sp = newSp / MaxSp;
		}
		SetSp(sp);
	}

	public void ChangeSp(float newSp)
	{
		ChangeSp(newSp, m_MaxSp);
	}

	public void RefreshPos(int pos)
	{
		string empty = string.Empty;
		SetPos(empty);
	}

	public void RefreshNetState(int state)
	{
		string empty = string.Empty;
		SetSignal(empty);
	}

	public void RefreshIsReady(bool isReady)
	{
		SetState(isReady);
	}

	public ulong GetPlayerId()
	{
		return m_PlayerId;
	}

	private void RefreshHeadIcon(int id, int lastHeroId)
	{
		string playerIconUrl = StoreManager.GetStore<MultiTeamStore>().GetPlayerIconUrl(m_PlayerId, 4, id);
		if (m_CachedIconPlayerId == m_PlayerId && m_CachedIconHeroId == id && m_CachedHeadUrl == playerIconUrl)
		{
			return;
		}
		int num = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID"));
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE"));
		if (id == num || id == num2)
		{
			LuaManager.GetLuaEnv().NewTable().Set("sex", (id != num) ? 1 : 0);
			StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(m_PlayerId, 4, SetHeroImg, id);
		}
		else
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((ClothingId != 0) ? ClothingId : HeroId);
			if (data != null && data.avatarTexture.Length > 1)
			{
				string heroIcon = data.avatarTexture[1];
				SetHeroIcon(heroIcon);
			}
		}
		m_CachedIconHeroId = id;
		m_CachedIconPlayerId = m_PlayerId;
		m_CachedHeadUrl = playerIconUrl;
	}

	private void SetHeroImg(Texture2D texture)
	{
		if (m_Texture != null)
		{
			PhotoManager.ReleaseTexture(m_Texture);
		}
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
		m_ImgIconHero.SetSprite(sprite);
		m_Texture = texture;
	}

	private void SetSign(int sign)
	{
		if (sign <= 100)
		{
			m_SignList.get_Item(0)?.SetActive(value: true);
			m_SignList.get_Item(1)?.SetActive(value: false);
			m_SignList.get_Item(2)?.SetActive(value: false);
		}
		else if (sign > 100 && sign <= 200)
		{
			m_SignList.get_Item(0)?.SetActive(value: false);
			m_SignList.get_Item(1)?.SetActive(value: true);
			m_SignList.get_Item(2)?.SetActive(value: false);
		}
		else if (sign > 200)
		{
			m_SignList.get_Item(0)?.SetActive(value: false);
			m_SignList.get_Item(1)?.SetActive(value: false);
			m_SignList.get_Item(2)?.SetActive(value: true);
		}
	}

	private void InitStaticUI()
	{
		m_GoEmpty = bind.GetComponent<RectTransform>("go_empty").gameObject;
		m_BtnEmpty = bind.GetComponent<LButton>("btn_empty");
		m_GoMember = bind.GetComponent<RectTransform>("go_member").gameObject;
		m_ImgIconHero = bind.GetComponent<LImage>("img_texIconHeroM");
		m_ImgHp = bind.GetComponent<LImage>("img_hp");
		m_ImgSp = bind.GetComponent<LImage>("img_sp");
		m_TxtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_ImgSign = bind.GetComponent<LImage>("img_sign");
		m_ImgPos = bind.GetComponent<LImage>("img_pos");
		m_ImgState = bind.GetComponent<LImage>("img_state");
		m_TxtPos = bind.GetComponent<LTextMeshProUGUI>("tex_pos");
		m_Sign_01 = bind.GetComponent<RectTransform>("img_sign_1")?.gameObject;
		m_Sign_02 = bind.GetComponent<RectTransform>("img_sign_2")?.gameObject;
		m_Sign_03 = bind.GetComponent<RectTransform>("img_sign_3")?.gameObject;
		m_SignList.Add(m_Sign_01);
		m_SignList.Add(m_Sign_02);
		m_SignList.Add(m_Sign_03);
		if (m_Sign_01 == null)
		{
			LogError("img_sign_1");
		}
		if (m_Sign_02 == null)
		{
			LogError("img_sign_2");
		}
		if (m_Sign_03 == null)
		{
			LogError("img_sign_3");
		}
		if (m_TxtPos == null)
		{
			LogError("txt_pos");
		}
		if (m_GoEmpty == null)
		{
			LogError("go_empty");
		}
		if (m_BtnEmpty == null)
		{
			LogError("btn_empty");
		}
		if (m_GoMember == null)
		{
			LogError("go_member");
		}
		if (m_ImgIconHero == null)
		{
			LogError("img_texIconHeroM");
		}
		if (m_ImgHp == null)
		{
			LogError("img_hp");
		}
		if (m_ImgSp == null)
		{
			LogError("img_sp");
		}
		if (m_TxtName == null)
		{
			LogError("txt_name");
		}
		if (m_ImgSign == null)
		{
			LogError("img_sign");
		}
		if (m_ImgPos == null)
		{
			LogError("img_pos");
		}
		if (m_ImgState == null)
		{
			LogError("img_state");
		}
	}

	private void ClearStaticUI()
	{
		m_GoEmpty = null;
		m_BtnEmpty = null;
		m_GoMember = null;
		m_ImgIconHero = null;
		m_ImgHp = null;
		m_ImgSp = null;
		m_TxtName = null;
		m_ImgSign = null;
		m_ImgPos = null;
		m_ImgState = null;
		m_TxtPos = null;
	}

	private void SetEmptyVisible(bool visible)
	{
		m_GoEmpty?.SetActive(visible);
	}

	private void SetMemberVisible(bool visible)
	{
		m_GoMember?.SetActive(visible);
	}

	private void SetBtnEmptyListener(UnityAction action)
	{
		m_BtnEmpty?.onClick.AddListener(action);
	}

	private void RemoveMemberVisible()
	{
		m_BtnEmpty?.onClick.RemoveAllListeners();
	}

	private void SetHeroIcon(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_ImgIconHero?.LoadSprite(icon);
		}
	}

	private void SetHp(float hp)
	{
		if (m_ImgHp != null)
		{
			m_ImgHp.fillAmount = hp;
		}
	}

	private void SetSp(float sp)
	{
		if (m_ImgSp != null)
		{
			m_ImgSp.fillAmount = sp;
		}
	}

	private void SetName(string name)
	{
		if (m_TxtName != null)
		{
			m_TxtName.text = name;
		}
	}

	private void SetSignal(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_ImgSign?.LoadSprite(icon);
		}
	}

	private void SetPos(string pos)
	{
		if (!string.IsNullOrEmpty(pos))
		{
			m_ImgPos?.LoadSprite(pos);
		}
	}

	private void SetState(bool state)
	{
		LImage imgState = m_ImgState;
		if ((object)imgState == null || imgState.gameObject.activeSelf != state)
		{
			m_ImgState?.gameObject.SetActive(state);
		}
	}

	private void SetPosText(string pos)
	{
		if (m_TxtPos != null)
		{
			m_TxtPos.text = pos;
		}
	}

	private void LogError(string message)
	{
		MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", message, gameObject.name);
	}
}
