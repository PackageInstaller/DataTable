using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpBackgroundController : MonoBehaviour
{
	public int currentLevel = 1;

	public float 前景上升速度 = 1f;

	public float 背景上升速度 = 0.6f;

	public float 风扇旋转速度 = 30f;

	public GameObject fan;

	public GameObject bg;

	public GameObject fg;

	public List<LobbyPlatformJumpBackgroundGroup> listBackGroundGroup;

	private LobbyPlatformJumpBackgroundGroup GBENDNJGNLE;

	private int LDCHENNMHPI = 999;

	private float PAPJFMCLLPA = -1f;

	public float startFallingPos;

	private LobbyPlatformJumpGameController DGJEDKHAKHC;

	private void OnDestroy()
	{
		DGJEDKHAKHC = null;
	}

	public void KHCNCFCDEDE(int JFDBEBMJNEE = -1)
	{
		if (JFDBEBMJNEE < 0)
		{
			JFDBEBMJNEE = LDCHENNMHPI + 1;
			if (JFDBEBMJNEE >= listBackGroundGroup.Count)
			{
				JFDBEBMJNEE = 0;
			}
		}
		if (LDCHENNMHPI != JFDBEBMJNEE)
		{
			LDCHENNMHPI = JFDBEBMJNEE;
			if (GBENDNJGNLE != null)
			{
				GBENDNJGNLE.BNMIMODLHDJ();
				listBackGroundGroup.get_Item(LDCHENNMHPI).GMBOFEDBOPI(GBENDNJGNLE);
			}
			GBENDNJGNLE = listBackGroundGroup.get_Item(LDCHENNMHPI);
			bg = GBENDNJGNLE.bg;
			fg = GBENDNJGNLE.fg;
			fan = GBENDNJGNLE.fan;
		}
	}

	public void ODKLNBBGFJN(Camera NBKOHMKKJII)
	{
		float y = NBKOHMKKJII.transform.position.y;
		if (PAPJFMCLLPA < 0f)
		{
			PAPJFMCLLPA = y;
		}
		float num = y - PAPJFMCLLPA;
		if (bg != null)
		{
			bg.transform.localPosition += new Vector3(0f, num * (1f - 背景上升速度), 0f);
		}
		if (fg != null)
		{
			fg.transform.localPosition += new Vector3(0f, num * (1f - 前景上升速度), 0f);
		}
		if (fan != null)
		{
			fan.transform.Rotate(0f, 0f, 风扇旋转速度 * Time.deltaTime);
		}
		if (GBENDNJGNLE != null)
		{
			GBENDNJGNLE.EILENGLONBK();
			GBENDNJGNLE.OFIELCIJGDO();
			GBENDNJGNLE.FJDIEKHEMBL(y, DGJEDKHAKHC.JKGDNKAHFFM, DGJEDKHAKHC.ENOIKPHAMPL);
		}
		PAPJFMCLLPA = y;
	}

	public void LPGHBBNLIFA()
	{
		DGJEDKHAKHC = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB;
		KHCNCFCDEDE(0);
	}
}
