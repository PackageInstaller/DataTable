using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellNestCoopCatchTeamInfo : UIModule
{
	private const string C_KIBO_PET = "UI/Texture/PetPixelIcon/tex_icon_pet_{0}_1.png";

	private const string C_KIBO_PET_COLOR = "UI/Texture/PetPixelIcon/tex_icon_pet_ys{0}{1}_1.png";

	private const string C_KIBO_BACK = "UI/Icon/Pet/tex_icon_pet_{0}.png";

	private GameObject root;

	private LTextMeshProUGUI m_Name;

	private LTextMeshProUGUI m_CardCount;

	private LImage m_HeadImage;

	private GameObject pixelPetObj;

	private GameObject connectObj;

	private GameObject disConnectObj;

	private LImage m_backgroundPetImage1;

	private LImage m_backgroundPetImage2;

	private LImage m_pixelPetImage;

	private GameObject showPetBtnTip;

	private CellPixelPet m_CellPixelPet;

	private Animation anim;

	private bool catchSuccess;

	private PetSpecialType special;

	private Texture2D m_headTexCache;

	private bool m_isDestroy;

	public void SetVisible(bool visible)
	{
		root.SetActive(visible);
	}

	public override void Created()
	{
		InitUI();
		m_isDestroy = false;
	}

	public override void Destroy()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(m_CellPixelPet);
		m_Name = null;
		if (m_headTexCache != null)
		{
			PhotoManager.ReleaseTexture(m_headTexCache);
			m_headTexCache = null;
		}
		base.Destroy();
		m_isDestroy = true;
	}

	private void InitUI()
	{
		root = bind.GetComponent<RectTransform>("root").gameObject;
		m_Name = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_CardCount = bind.GetComponent<LTextMeshProUGUI>("cardCount");
		m_HeadImage = bind.GetComponent<LImage>("headImage");
		pixelPetObj = bind.GetComponent<RectTransform>("pixelPet").gameObject;
		connectObj = bind.GetComponent<RectTransform>("connect").gameObject;
		disConnectObj = bind.GetComponent<RectTransform>("disConnect").gameObject;
		m_backgroundPetImage1 = bind.GetComponent<LImage>("backgroundPetImage1");
		m_backgroundPetImage2 = bind.GetComponent<LImage>("backgroundPetImage2");
		m_pixelPetImage = bind.GetComponent<LImage>("pixelPetImage");
		showPetBtnTip = bind.GetComponent<RectTransform>("showPetButtonTip").gameObject;
		m_CellPixelPet = UIEntityRegistry.CreateAndAddEntity<CellPixelPet, GameObject>(pixelPetObj, this);
		anim = gameObject.GetComponent<Animation>();
	}

	public void SetName(string name)
	{
		m_Name.text = name;
		SetVisible(visible: true);
	}

	public void SetCardCount(int count)
	{
		m_CardCount.text = $"x{count}";
	}

	public void SetNpcHeadImage(int heroId)
	{
		showPetBtnTip.SetActive(value: false);
		m_HeadImage.LoadSprite("Assets/Arts/UI/Icon/HeroS/tex_icon_hero_s_" + heroId + ".png", isAtlas: false);
	}

	public void SetHeadImage(long playerId, int heroId)
	{
		if (AzurWorld.playerMgr.myPlayerId != playerId || AppConfigManager.IsMobilePlatformForUI)
		{
			showPetBtnTip.SetActive(value: false);
		}
		int num = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID"));
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE"));
		if (heroId == num || heroId == num2)
		{
			StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon((ulong)playerId, 3, (Texture2D tex) =>
			{
				if (!(tex == null))
				{
					if (m_isDestroy || m_HeadImage == null)
					{
						PhotoManager.ReleaseTexture(tex);
					}
					else
					{
						if (m_headTexCache != null && m_headTexCache != tex)
						{
							PhotoManager.ReleaseTexture(m_headTexCache);
						}
						m_headTexCache = tex;
						Sprite sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
						m_HeadImage.sprite = sprite;
						m_HeadImage.preserveAspect = true;
						m_HeadImage.rectTransform.localScale = new Vector3(1.3f, 1.3f, 1f);
					}
				}
			}, heroId);
		}
		else
		{
			SetNpcHeadImage(heroId);
		}
	}

	public void SetCatchPetInfo(PetData petData)
	{
		pixelPetObj.SetActive(value: true);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("filterType", 1);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		luaTable2.Set("guid", petData.guid);
		luaTable2.Set("id", petData.configId);
		luaTable2.Set("rank", petData.rank);
		luaTable2.Set("lv", petData.lv);
		luaTable2.Set("grade", petData.grade);
		luaTable2.Set("color", petData.color);
		luaTable2.Set("special", (int)petData.special);
		luaTable.Set("petInfo", luaTable2);
		m_CellPixelPet?.SetPetDataContent(petData.guid, luaTable);
		catchSuccess = true;
		special = petData.special;
		m_backgroundPetImage1.LoadSprite($"UI/Icon/Pet/tex_icon_pet_{petData.configId}.png");
		m_backgroundPetImage2.LoadSprite($"UI/Icon/Pet/tex_icon_pet_{petData.configId}.png");
		if (petData.color == 0)
		{
			m_pixelPetImage.LoadSprite($"UI/Texture/PetPixelIcon/tex_icon_pet_{petData.configId}_1.png", isAtlas: false);
		}
		else if (petData.color == 1)
		{
			m_pixelPetImage.LoadSprite(string.Format("UI/Texture/PetPixelIcon/tex_icon_pet_ys{0}{1}_1.png", "", petData.configId), isAtlas: false);
		}
		else
		{
			m_pixelPetImage.LoadSprite($"UI/Texture/PetPixelIcon/tex_icon_pet_ys{petData.color}{petData.configId}_1.png", isAtlas: false);
		}
		PlaySuccessAnimation();
	}

	private void PlaySuccessAnimation()
	{
		if (special == PetSpecialType.PstNormal)
		{
			anim.Play("anim_nest_petcatch_normal");
			GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_QiBo_Gold");
		}
		else
		{
			anim.Play("anim_nest_petcatch_special");
			GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_QiBo_Laser");
		}
	}

	public void InitAnimation()
	{
		if (catchSuccess)
		{
			if (special == PetSpecialType.PstNormal)
			{
				anim.Play("anim_nest_petcatch_normal_init");
			}
			else
			{
				anim.Play("anim_nest_petcatch_special_init");
			}
		}
		else
		{
			anim.Play("anim_nest_petcatch_init");
		}
	}

	public void SetPlayerState(ulong playerId)
	{
		NestCoopPlayerState playerState = AzurWorld.NestCoopMgr.GetPlayerState((int)playerId);
		SetNetDisconnect(playerState == NestCoopPlayerState.NcpsQuit);
	}

	public void ChangePlayerState(NestCoopPlayerState state)
	{
		SetNetDisconnect(state == NestCoopPlayerState.NcpsQuit);
	}

	public void SetNetDisconnect(bool disconnect)
	{
		connectObj.SetActive(!disconnect);
		disConnectObj.SetActive(disconnect);
	}
}
