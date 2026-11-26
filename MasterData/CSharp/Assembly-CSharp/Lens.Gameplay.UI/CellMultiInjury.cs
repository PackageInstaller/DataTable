using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellMultiInjury : UIModule
{
	private TimerComponent m_TimerComponent;

	private int m_PlayerId;

	private int m_HeroConfigId;

	private MultTeamNumData m_teamData;

	private LImage m_ImgHead;

	private GameObject m_GoContent;

	private LImage m_Slider;

	private LTextMeshProUGUI m_TextName;

	private LTextMeshProUGUI m_TextNumber;

	private GameObject m_GoFill;

	private LUIStateController m_StateController;

	private LTextMeshProUGUI m_TextP;

	private int m_Number;

	private int m_TargetNumber;

	public float m_Decay = 0.8f;

	public float m_largeDecay = 0.7f;

	public int m_largeThershold = 100;

	public float m_smallDecay = 0.9f;

	public int m_smallThershold = 10;

	private Texture2D m_Texture;

	public override void Created()
	{
		InitStaticUI();
		m_TimerComponent = AddComponent<TimerComponent>();
	}

	public override void Destroy()
	{
		ClearStaticUI();
		m_TimerComponent.RemoveTimer("timer_num");
		m_TimerComponent.ClearTimer();
		base.Destroy();
	}

	public bool Init(int playerId)
	{
		bool result = m_PlayerId != playerId;
		m_PlayerId = playerId;
		RefreshTeamPos();
		return result;
	}

	public int GetPlayerId()
	{
		return m_PlayerId;
	}

	public void SetActive(bool active)
	{
		gameObject.SetActive(active);
	}

	public void SetNumber(int number)
	{
		if (!(m_TextNumber != null))
		{
			return;
		}
		m_TargetNumber = number;
		if (m_TargetNumber == m_Number)
		{
			return;
		}
		m_TimerComponent.RemoveTimer("timer_num");
		float decay = m_Decay;
		int num = Mathf.Abs(m_TargetNumber - m_Number);
		if ((float)num > m_largeDecay)
		{
			decay = m_largeDecay;
		}
		else if ((float)num < m_smallDecay)
		{
			decay = m_smallDecay;
		}
		m_TimerComponent.AddTimer("timer_num", (float t) =>
		{
			if (m_Number == m_TargetNumber)
			{
				m_TimerComponent.RemoveTimer("timer_num");
			}
			else
			{
				int num2 = m_TargetNumber - m_Number;
				num2 = (int)((float)num2 * decay);
				m_Number = m_TargetNumber - num2;
				m_TextNumber.text = m_Number.ToString();
			}
		}, 0.033f);
	}

	public void SetName(string name)
	{
		if (m_TextName != null)
		{
			m_TextName.text = name;
		}
	}

	public void SetHeadById(int Id, int clothingId)
	{
		m_HeroConfigId = Id;
		int intVal = TDGameTable.GetData("AVATAR_HERO_ID").intVal;
		int intVal2 = TDGameTable.GetData("AVATAR_HERO_ID_MALE").intVal;
		if (Id == intVal || Id == intVal2)
		{
			if (parent is ModuleMultiDamageStatistics moduleMultiDamageStatistics)
			{
				moduleMultiDamageStatistics.LoadPlayerHead((uint)m_PlayerId, 4, m_HeroConfigId, SetHeroImg);
			}
			else
			{
				StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon((uint)m_PlayerId, 4, SetHeroImg, m_HeroConfigId);
			}
			return;
		}
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((clothingId != 0) ? clothingId : Id);
		if (data != null && data.avatarTexture.Length > 2)
		{
			string head = data.avatarTexture[2];
			SetHead(head);
		}
	}

	private void SetHeroImg(Texture2D texture)
	{
		if (m_Texture != null)
		{
			PhotoManager.ReleaseTexture(m_Texture);
		}
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
		m_ImgHead.SetSprite(sprite);
		m_Texture = texture;
	}

	public void SetHead(string head)
	{
		if (!string.IsNullOrEmpty(head))
		{
			m_ImgHead?.LoadSprite(head);
		}
	}

	public void SetSlider(float value)
	{
		if (m_Slider != null)
		{
			if (value <= 0f)
			{
				m_Slider.fillAmount = 0f;
			}
			else
			{
				m_Slider.fillAmount = value;
			}
		}
	}

	public float GetSliderWidth()
	{
		if (m_Slider != null)
		{
			return m_Slider.rectTransform.rect.width;
		}
		return 0f;
	}

	public void SetContentVisible(bool visible)
	{
		m_GoContent?.SetActive(visible);
	}

	public void SetFillColor(Color color)
	{
		if (m_GoFill != null)
		{
			m_GoFill.GetComponent<LImage>().color = color;
		}
	}

	public void RefreshTeamPos()
	{
		m_teamData = AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId((uint)m_PlayerId);
		int teamPos = m_teamData?.TeamPos ?? (-1);
		if (teamPos < 0)
		{
			List<long> value;
			using (AzurCollectionPool<List<long>, long>.Get(out value))
			{
				PlayerUnitHelper.GetPlayerTeamHero(ref value);
				if (!value.Contains((uint)m_PlayerId))
				{
					value.Add((uint)m_PlayerId);
				}
				value.Sort();
				teamPos = 0;
				foreach (long item in value)
				{
					if (item > (uint)m_PlayerId)
					{
						break;
					}
					MultTeamNumData teamDataInPlayerId = AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId(item);
					if (teamDataInPlayerId == null || teamDataInPlayerId.TeamPos < 0)
					{
						while (value.Exists((long id) =>
						{
							MultTeamNumData teamDataInPlayerId2 = AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId(id);
							return teamDataInPlayerId2 != null && teamDataInPlayerId2.TeamPos == teamPos;
						}))
						{
							teamPos++;
						}
						if (item == (uint)m_PlayerId)
						{
							break;
						}
						teamPos++;
					}
				}
			}
		}
		teamPos++;
		m_StateController.SetToUIState(ZString.Format("{0}p", teamPos));
		m_TextP.text = ZString.Format("{0}P", teamPos);
	}

	private void InitStaticUI()
	{
		m_ImgHead = bind.GetComponent<LImage>("img_head");
		m_GoContent = bind.GetComponent<RectTransform>("go_content")?.gameObject;
		m_Slider = bind.GetComponent<LImage>("l_Slider");
		m_TextName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_TextNumber = bind.GetComponent<LTextMeshProUGUI>("txt_number");
		m_GoFill = bind.GetComponent<RectTransform>("Fill")?.gameObject;
		m_StateController = bind.GetComponent<LUIStateController>("ui_state_ctrl");
		m_TextP = bind.GetComponent<LTextMeshProUGUI>("txt_P");
		_ = m_GoFill != null;
		if (m_ImgHead == null)
		{
			MJLog.LogError("Multi Team Get img_head failed, gameobject name: {0}", gameObject.name);
		}
		if (m_GoContent == null)
		{
			MJLog.LogError("Multi Team Get go_content failed, gameobject name: {0}", gameObject.name);
		}
		if (m_Slider == null)
		{
			MJLog.LogError("Multi Team Get l_Slider failed, gameobject name: {0}", gameObject.name);
		}
		if (m_TextName == null)
		{
			MJLog.LogError("Multi Team Get txt_name failed, gameobject name: {0}", gameObject.name);
		}
		if (m_TextNumber == null)
		{
			MJLog.LogError("Multi Team Get txt_number failed, gameobject name: {0}", gameObject.name);
		}
		m_TextNumber.text = "0";
		m_Number = 0;
		m_TargetNumber = 0;
	}

	private void ClearStaticUI()
	{
		m_ImgHead = null;
		m_GoContent = null;
		m_Slider = null;
		m_TextName = null;
		m_TextNumber = null;
		m_GoFill = null;
		m_Number = 0;
		m_TargetNumber = 0;
	}
}
