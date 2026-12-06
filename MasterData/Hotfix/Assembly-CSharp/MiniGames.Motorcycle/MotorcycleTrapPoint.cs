using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleTrapPoint : MonoBehaviour
{
	public uint trapId;

	public PDMIFAEHPKD trapData;

	private List<Transform> ODFJMDIFLHB = new List<Transform>();

	private bool LEEEOEJCBFP;

	private bool PAHMKIEKBLD;

	private void Update()
	{
		if (trapData == null)
		{
			return;
		}
		Player player = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
		if (!LEEEOEJCBFP && player.transform.position.z >= transform.position.z - (float)trapData.EDPBBNNPHKP)
		{
			LEEEOEJCBFP = true;
			GJLOKMHCKKP(ECACABAAFDJ: true);
		}
		if (!PAHMKIEKBLD && player.transform.position.z >= transform.position.z - (float)trapData.HKJOAMPINFL)
		{
			PAHMKIEKBLD = true;
			MotorcycleTrapBullet motorcycleTrapBullet = Singleton<DPONOAHHMCK>.Instance.FFABOFOGEDF(trapData.CPGADMGNLJK);
			if (motorcycleTrapBullet != null)
			{
				Vector3 mNINGHEOHOK = transform.position + new Vector3(0f, 10f, 0L - (long)trapData.HKJOAMPINFL);
				motorcycleTrapBullet.LPGHBBNLIFA(mNINGHEOHOK, this);
			}
		}
	}

	public void LPGHBBNLIFA(uint NINJDKOCCJM)
	{
		trapId = NINJDKOCCJM;
		trapData = LKPKEOCIFAI.CEJBLEFHLPB.GetDataById(NINJDKOCCJM);
	}

	private void Awake()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			ODFJMDIFLHB.Add(transform.GetChild(i));
		}
	}

	public void Reset()
	{
		LEEEOEJCBFP = false;
		PAHMKIEKBLD = false;
		GJLOKMHCKKP(ECACABAAFDJ: false);
	}

	public void GJLOKMHCKKP(bool ECACABAAFDJ)
	{
		for (int i = 0; i < ODFJMDIFLHB.Count; i++)
		{
			ODFJMDIFLHB.get_Item(i).KJKHOEOBEPE(ECACABAAFDJ);
		}
	}
}
