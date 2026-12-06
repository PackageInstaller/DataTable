using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dExpressionController : MonoBehaviour, CAKKIBNOMFF
{
	[SerializeField]
	public CustomLive2dExpressionList ExpressionsList;

	public int CurrentExpressionIndex = -1;

	public int LastIndex = -1;

	private int MDJIDKIKBHI = -1;

	private int CKGKPKKGJCO;

	[CompilerGenerated]
	private string KCOKEFFAJHN__BackingField;

	[CompilerGenerated]
	private float NEJKADLLNDH__BackingField;

	public float PlayedTime;

	public int LastFrameCount;

	private CustomLive2dRender[] ANCKJMIDEKO;

	[CompilerGenerated]
	private readonly bool EMKALNECDBI__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	public string MIJNCIKHCJD
	{
		[CompilerGenerated]
		get
		{
			return KCOKEFFAJHN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCOKEFFAJHN__BackingField = value;
		}
	}

	public float LHADIMPONHF
	{
		[CompilerGenerated]
		get
		{
			return NEJKADLLNDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEJKADLLNDH__BackingField = value;
		}
	}

	private CustomLive2dRender[] DHCNFBDKPOI
	{
		get
		{
			if (ANCKJMIDEKO == null)
			{
				ANCKJMIDEKO = GetComponentsInChildren<CustomLive2dRender>();
			}
			return ANCKJMIDEKO;
		}
	}

	public int FHLFFMNNOAP => EBAALPIFLFI.HNMCCCDFKGG;

	public bool CHNIADMGAJM
	{
		[CompilerGenerated]
		get
		{
			return EMKALNECDBI__BackingField;
		}
	}

	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	private void DNGJCMIHIAH()
	{
		MIJNCIKHCJD = null;
		LHADIMPONHF = 0f;
		CustomLive2dRender[] array = DHCNFBDKPOI;
		foreach (CustomLive2dRender customLive2dRender in array)
		{
			if (customLive2dRender != null)
			{
				customLive2dRender.DNGJCMIHIAH();
			}
		}
	}

	public void NNANHFAGKBI(float LMPKNNDBFFF)
	{
		int lastFrameCount = LastFrameCount;
		PlayedTime = ((float.IsNaN(LMPKNNDBFFF) || LMPKNNDBFFF < 0f) ? 0f : LMPKNNDBFFF);
		if (float.IsPositiveInfinity(PlayedTime))
		{
			PlayedTime = float.MaxValue;
		}
		float num = PlayedTime * 60f;
		LastFrameCount = ((num >= 2.1474836E+09f) ? int.MaxValue : Mathf.FloorToInt(num));
		if (!enabled || !EFIOELBLACP(CurrentExpressionIndex))
		{
			DNGJCMIHIAH();
			return;
		}
		if (LastIndex != CurrentExpressionIndex)
		{
			MDJIDKIKBHI = (EFIOELBLACP(LastIndex) ? LastIndex : (-1));
			CKGKPKKGJCO = lastFrameCount;
			LastIndex = CurrentExpressionIndex;
		}
		NMJAHNNAKKL(ExpressionsList.ListExpression[CurrentExpressionIndex], LastFrameCount, FLNBEALJHHG: true);
	}

	private bool EFIOELBLACP(int JFDBEBMJNEE)
	{
		if (ExpressionsList != null && ExpressionsList.ListExpression != null && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < ExpressionsList.ListExpression.Length)
		{
			return ExpressionsList.ListExpression[JFDBEBMJNEE] != null;
		}
		return false;
	}

	public void IFEOEGOLKAI()
	{
		if (!enabled || !EFIOELBLACP(CurrentExpressionIndex))
		{
			DNGJCMIHIAH();
		}
		else if (LastIndex != CurrentExpressionIndex)
		{
			APPPANLOJDL(CurrentExpressionIndex);
		}
		else
		{
			OFBIIGDOPMB();
		}
	}

	public void IFEOEGOLKAI(bool GJJLGOCDMBK)
	{
		if (!enabled || !EFIOELBLACP(CurrentExpressionIndex))
		{
			DNGJCMIHIAH();
			return;
		}
		if (!GJJLGOCDMBK)
		{
			NNANHFAGKBI(PlayedTime);
			return;
		}
		CustomLive2dExpressionData customLive2dExpressionData = ExpressionsList.ListExpression[CurrentExpressionIndex];
		LastFrameCount = Math.Max(0, customLive2dExpressionData.FrameCount);
		PlayedTime = (float)LastFrameCount / 60f;
		LastIndex = CurrentExpressionIndex;
		NMJAHNNAKKL(customLive2dExpressionData, LastFrameCount, FLNBEALJHHG: false);
	}

	private void OnDisable()
	{
		DNGJCMIHIAH();
	}

	public string KCFOJIBKGHI()
	{
		if (ExpressionsList == null || ExpressionsList.ListExpression == null || ExpressionsList.ListExpression.Length == 0)
		{
			return string.Empty;
		}
		if (CurrentExpressionIndex < 0 || CurrentExpressionIndex >= ExpressionsList.ListExpression.Length)
		{
			CustomLive2dExpressionData customLive2dExpressionData = ExpressionsList.ListExpression[0];
			if (!(customLive2dExpressionData != null))
			{
				return string.Empty;
			}
			return customLive2dExpressionData.ExpressionName;
		}
		CustomLive2dExpressionData customLive2dExpressionData2 = ExpressionsList.ListExpression[CurrentExpressionIndex];
		if (!(customLive2dExpressionData2 != null))
		{
			return string.Empty;
		}
		return customLive2dExpressionData2.ExpressionName;
	}

	public void APPPANLOJDL(int JFDBEBMJNEE)
	{
		if (!EFIOELBLACP(JFDBEBMJNEE))
		{
			CurrentExpressionIndex = JFDBEBMJNEE;
			LastIndex = -1;
			MDJIDKIKBHI = -1;
			DNGJCMIHIAH();
		}
		else if (LastIndex != JFDBEBMJNEE || CurrentExpressionIndex != JFDBEBMJNEE)
		{
			Debug.Log($"[Live2d] Start Play Expression {JFDBEBMJNEE}");
			MDJIDKIKBHI = (EFIOELBLACP(LastIndex) ? LastIndex : (-1));
			CKGKPKKGJCO = LastFrameCount;
			CurrentExpressionIndex = JFDBEBMJNEE;
			LastIndex = JFDBEBMJNEE;
			NNANHFAGKBI(0f);
		}
	}

	private void Start()
	{
		if (ExpressionsList == null)
		{
			Debug.LogError(gameObject.name + " 缺少CustomLive2dExpressionController");
		}
	}

	public int CMHGEDJMCAC(string ELCCGHFPCJJ)
	{
		if (ExpressionsList != null && ExpressionsList.ListExpression != null)
		{
			for (int i = 0; i < ExpressionsList.ListExpression.Length; i++)
			{
				CustomLive2dExpressionData customLive2dExpressionData = ExpressionsList.ListExpression[i];
				if (customLive2dExpressionData == null || string.IsNullOrEmpty(customLive2dExpressionData.ExpressionName))
				{
					continue;
				}
				if (!string.IsNullOrEmpty(ELCCGHFPCJJ))
				{
					if (customLive2dExpressionData.ExpressionName.ToLower().Contains(ELCCGHFPCJJ.ToLower()))
					{
						return i;
					}
				}
				else if (customLive2dExpressionData.ExpressionName.Contains("Idle"))
				{
					return i;
				}
			}
		}
		return 0;
	}

	private void NMJAHNNAKKL(CustomLive2dExpressionData OCMDNBHCBEH, int EKBHLHACOJD, bool FLNBEALJHHG)
	{
		CustomLive2dExpressionData customLive2dExpressionData = (EFIOELBLACP(MDJIDKIKBHI) ? ExpressionsList.ListExpression[MDJIDKIKBHI] : null);
		bool flag = FLNBEALJHHG && OCMDNBHCBEH.FadeInTime > 0f && customLive2dExpressionData != null && PlayedTime < OCMDNBHCBEH.FadeInTime;
		float dEFOAMHMDLH = (flag ? Mathf.Clamp01(PlayedTime / OCMDNBHCBEH.FadeInTime) : 1f);
		MIJNCIKHCJD = (flag ? (customLive2dExpressionData.ExpressionName ?? string.Empty) : null);
		LHADIMPONHF = (flag ? customLive2dExpressionData.MouthOpenValue : 0f);
		int pMPFKPHJBBP = (flag ? Mathf.Clamp(CKGKPKKGJCO, 0, Math.Max(0, customLive2dExpressionData.FrameCount)) : 0);
		CustomLive2dRender[] array = DHCNFBDKPOI;
		foreach (CustomLive2dRender customLive2dRender in array)
		{
			if (customLive2dRender == null)
			{
				continue;
			}
			if (!OCMDNBHCBEH.BAJFDJFMNKF(customLive2dRender.name, EKBHLHACOJD, out var DCNCKLOKFJM))
			{
				DCNCKLOKFJM = default;
			}
			if (flag)
			{
				if (!customLive2dExpressionData.BAJFDJFMNKF(customLive2dRender.name, pMPFKPHJBBP, out var DCNCKLOKFJM2))
				{
					DCNCKLOKFJM2 = default;
				}
				customLive2dRender.NCAILFMGFEB(DCNCKLOKFJM2, DCNCKLOKFJM, dEFOAMHMDLH);
			}
			else
			{
				customLive2dRender.DEGFHNBJCNJ(DCNCKLOKFJM);
			}
		}
	}

	public void OFBIIGDOPMB()
	{
		NNANHFAGKBI(PlayedTime);
		PlayedTime += Time.deltaTime;
	}
}
