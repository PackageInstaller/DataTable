using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueInsideDragonEvolution : UIModule
{
	private const string IMG_LEVEL = "img_Level";

	private const string IMG_NUM = "img_Num";

	private const string IMG_LEVEL_1 = "img_level_1";

	private const string IMG_LEVEL_2 = "img_level_2";

	private const string IMG_LEVEL_GET = "img_level_get";

	private const string IMG_LEVEL_LOSE = "img_level_lose";

	private const string IMG_NUM_DEFULT_1 = "img_num_defult_1";

	private const string IMG_NUM_DEFULT_2 = "img_num_defult_2";

	private const string IMG_NUM_LEVEL = "img_num_level";

	private const string IMG_NUM_LOSE = "img_num_lose";

	private const string ANI_EVOLUTION = "ani_Evolution";

	private const string DRAGONNUM = "dragonNum";

	private const string DRAGONLEVEL = "dragonLevel";

	private Dictionary<string, GameObject> go_dic;

	private bool isQuantityMeets;

	private bool isQuantityNum;

	private bool isEvolution;

	private bool m_isMeet;

	private bool m_meetNextProgress;

	private bool m_isDynamic;

	private bool m_isAcquire = true;

	private Animation m_aniEvolution;

	private TimerComponent m_timer;

	private GameObject m_dragonNum;

	private GameObject m_dragonLevel;

	private const string ani_loop = "anim_rogue_insideCarpItemStar_loop";

	private const string ani_loopLow = "anim_rogue_insideCarpItemStar_looplow";

	private const string ani_select = "anim_rogue_insideCarpItemStar_select";

	private const string ani_obtain = "anim_rogue_insideCarpItemStar_obtain";

	private const string ani_normal = "anim_rogue_insideCarpItemStar_normal";

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		go_dic = new Dictionary<string, GameObject>();
		go_dic.set_Item("img_Level", bind.GetComponent<RectTransform>("img_Level").gameObject);
		go_dic.set_Item("img_Num", bind.GetComponent<RectTransform>("img_Num").gameObject);
		go_dic.set_Item("img_level_1", bind.GetComponent<RectTransform>("img_level_1").gameObject);
		go_dic.set_Item("img_level_2", bind.GetComponent<RectTransform>("img_level_2").gameObject);
		go_dic.set_Item("img_level_get", bind.GetComponent<RectTransform>("img_level_get").gameObject);
		go_dic.set_Item("img_level_lose", bind.GetComponent<RectTransform>("img_level_lose").gameObject);
		go_dic.set_Item("img_num_defult_1", bind.GetComponent<RectTransform>("img_num_defult_1").gameObject);
		go_dic.set_Item("img_num_defult_2", bind.GetComponent<RectTransform>("img_num_defult_2").gameObject);
		go_dic.set_Item("img_num_level", bind.GetComponent<RectTransform>("img_num_level").gameObject);
		go_dic.set_Item("img_num_lose", bind.GetComponent<RectTransform>("img_num_lose").gameObject);
		m_aniEvolution = bind.GetComponent<Animation>("ani_Evolution");
		m_dragonNum = bind.GetComponent<RectTransform>("dragonNum").gameObject;
		m_dragonLevel = bind.GetComponent<RectTransform>("dragonLevel").gameObject;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
	}

	public void Refresh(int nowCarpNum, int needCarp, int num, bool evolution, bool isAcquire = true)
	{
		isEvolution = evolution;
		go_dic.get_Item("img_Level").SetActive(evolution);
		go_dic.get_Item("img_Num").SetActive(!evolution);
		m_isAcquire = isAcquire;
		isQuantityMeets = nowCarpNum >= needCarp;
		isQuantityNum = nowCarpNum >= num;
		if (evolution)
		{
			ShowLevel();
		}
		else
		{
			ShowNum();
		}
		ResetTimer();
		m_isMeet = false;
		m_meetNextProgress = false;
		if (m_isDynamic)
		{
			PlayAnim("anim_rogue_insideCarpItemStar_normal");
		}
	}

	private void ShowLevel()
	{
		go_dic.get_Item("img_level_1").SetActive(!isQuantityMeets);
		go_dic.get_Item("img_level_2").SetActive(isQuantityMeets);
		go_dic.get_Item("img_level_get").SetActive(value: false);
		go_dic.get_Item("img_level_lose").SetActive(value: false);
	}

	private void ShowNum()
	{
		go_dic.get_Item("img_num_defult_1").SetActive(!isQuantityNum);
		go_dic.get_Item("img_num_defult_2").SetActive(isQuantityNum);
		go_dic.get_Item("img_num_level").SetActive(value: false);
		go_dic.get_Item("img_num_lose").SetActive(value: false);
	}

	public void ShowHintEvolution()
	{
		if (!isEvolution)
		{
			ShowNum();
		}
		else
		{
			ShowLevel();
		}
		ResetTimer();
		if (m_isDynamic)
		{
			PlayAnim("anim_rogue_insideCarpItemStar_normal");
		}
	}

	public void HintSchedule(bool isMeet = false, bool isPlay = true)
	{
		m_isMeet = isMeet;
		bool flag = false;
		if (!isEvolution)
		{
			if (m_isAcquire)
			{
				flag = isMeet && !isQuantityNum;
				go_dic.get_Item("img_num_level").SetActive(flag);
			}
			else
			{
				flag = isMeet && isQuantityNum;
				go_dic.get_Item("img_num_lose").SetActive(flag);
			}
			go_dic.get_Item("img_num_defult_1").SetActive(!isMeet && !isQuantityNum);
			go_dic.get_Item("img_num_defult_2").SetActive(!flag && isQuantityNum);
		}
		else
		{
			if (m_isAcquire)
			{
				flag = isMeet && !isQuantityNum;
				go_dic.get_Item("img_level_get").SetActive(flag);
			}
			else
			{
				flag = isMeet && isQuantityNum;
				go_dic.get_Item("img_level_lose").SetActive(flag);
			}
			go_dic.get_Item("img_level_1").SetActive(!isMeet && !isQuantityMeets);
			go_dic.get_Item("img_level_2").SetActive(!flag && isQuantityMeets);
		}
		m_meetNextProgress = flag;
		if (!m_meetNextProgress)
		{
			if (m_isDynamic)
			{
				PlayAnim("anim_rogue_insideCarpItemStar_normal");
			}
			return;
		}
		if (!m_isDynamic)
		{
			if (!isEvolution)
			{
				m_dragonNum.SetActive(value: true);
			}
			else
			{
				m_dragonLevel.SetActive(value: true);
			}
			m_isDynamic = true;
		}
		if (!isPlay)
		{
			PlayAnimLoopLow();
			return;
		}
		ResetTimer();
		PlayAnimSelect();
	}

	public bool IsAlreadyExists()
	{
		if (!isQuantityMeets)
		{
			return isQuantityNum;
		}
		return true;
	}

	private void PlayAnim(string playName)
	{
		m_aniEvolution.Stop();
		m_aniEvolution.Play(playName);
	}

	public bool GetIsEvolution()
	{
		return isEvolution;
	}

	private void ResetTimer()
	{
		if (m_timer.FindTimer("PlayLoopStar"))
		{
			m_timer.RemoveTimer("PlayLoopStar");
		}
	}

	public void PlayAnimLoopLow(bool resetUI = false)
	{
		if (resetUI)
		{
			if (isEvolution)
			{
				go_dic.get_Item("img_Num").SetActive(value: false);
				go_dic.get_Item("img_Level").SetActive(value: true);
				go_dic.get_Item("img_level_1").SetActive(value: false);
				go_dic.get_Item("img_level_2").SetActive(value: false);
				go_dic.get_Item("img_level_get").SetActive(value: true);
				go_dic.get_Item("img_level_lose").SetActive(value: false);
			}
			else
			{
				go_dic.get_Item("img_Num").SetActive(value: true);
				go_dic.get_Item("img_Level").SetActive(value: false);
				go_dic.get_Item("img_num_defult_1").SetActive(value: false);
				go_dic.get_Item("img_num_defult_2").SetActive(value: false);
				go_dic.get_Item("img_num_level").SetActive(value: true);
				go_dic.get_Item("img_num_lose").SetActive(value: false);
			}
		}
		ResetTimer();
		PlayAnim("anim_rogue_insideCarpItemStar_looplow");
	}

	private void PlayAnimSelect()
	{
		PlayAnim("anim_rogue_insideCarpItemStar_select");
		m_timer.AddTimerOnce("PlayLoopStar", (float deltaTime) =>
		{
			PlayAnim("anim_rogue_insideCarpItemStar_loop");
		}, 1f);
	}

	private void PlayAnimObtain()
	{
		PlayAnim("anim_rogue_insideCarpItemStar_obtain");
	}

	public void CarpClickPlayAnimStar(RogueActivationStatus status, bool isSelect)
	{
		if (IsAlreadyExists() || m_isMeet)
		{
			switch (status)
			{
			case RogueActivationStatus.Obtain:
				HandleObtainStatus();
				break;
			case RogueActivationStatus.MultipleChoice:
				HandleMultipleChoiceStatus(isSelect);
				break;
			}
		}
	}

	private void HandleObtainStatus()
	{
		if (!m_isDynamic)
		{
			if (!isEvolution)
			{
				m_dragonNum.SetActive(value: true);
			}
			else
			{
				m_dragonLevel.SetActive(value: true);
			}
			m_isDynamic = true;
		}
		PlayAnimObtain();
	}

	private void HandleMultipleChoiceStatus(bool isSelect)
	{
		if (m_meetNextProgress)
		{
			if (isSelect)
			{
				PlayAnimSelect();
				AudioManager.Play("Play_SFX_System_UI_Roguelike_GainHalidom_LevelLightUp");
			}
			else
			{
				PlayAnimLoopLow();
			}
		}
		else
		{
			PlayAnim("anim_rogue_insideCarpItemStar_normal");
		}
	}
}
