using System;
using System.Text;
using LogEngine;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Runtime;

public class UnityWebRequestAgentHelper : WebRequestAgentHelperBase, IDisposable
{
	private UnityWebRequest LEEKLEJNHGE;

	private bool LOALNFOHCMF;

	private EventHandler<MFFNEKLJLGA> GMDFGCOKKLG;

	private EventHandler<DCFJHOKFGGF> PABDOECKEFC;

	private EventHandler<MPPFCMCKEIN> PCBGMCLAAKN;

	private int CGLGLCFHPNG;

	public override event EventHandler<MFFNEKLJLGA> BKMAEFCMMJP
	{
		add
		{
			GMDFGCOKKLG = (EventHandler<MFFNEKLJLGA>)Delegate.Combine(GMDFGCOKKLG, value);
		}
		remove
		{
			GMDFGCOKKLG = (EventHandler<MFFNEKLJLGA>)Delegate.Remove(GMDFGCOKKLG, value);
		}
	}

	public override event EventHandler<DCFJHOKFGGF> LHANIHCOFEB
	{
		add
		{
			PABDOECKEFC = (EventHandler<DCFJHOKFGGF>)Delegate.Combine(PABDOECKEFC, value);
		}
		remove
		{
			PABDOECKEFC = (EventHandler<DCFJHOKFGGF>)Delegate.Remove(PABDOECKEFC, value);
		}
	}

	public override event EventHandler<MPPFCMCKEIN> OBOBMPGDMHN
	{
		add
		{
			PCBGMCLAAKN = (EventHandler<MPPFCMCKEIN>)Delegate.Combine(PCBGMCLAAKN, value);
		}
		remove
		{
			PCBGMCLAAKN = (EventHandler<MPPFCMCKEIN>)Delegate.Remove(PCBGMCLAAKN, value);
		}
	}

	private void Update()
	{
		if (LEEKLEJNHGE == null)
		{
			return;
		}
		if (LEEKLEJNHGE.isNetworkError || LEEKLEJNHGE.isHttpError)
		{
			DCFJHOKFGGF dCFJHOKFGGF = DCFJHOKFGGF.CPHAJOBJLKL(LEEKLEJNHGE.error);
			PABDOECKEFC?.Invoke(this, dCFJHOKFGGF);
			global::CBJBMMNFNCJ<DCFJHOKFGGF>.ReleaseGlobal(dCFJHOKFGGF);
		}
		else if (!LEEKLEJNHGE.downloadHandler.isDone)
		{
			if (LEEKLEJNHGE.downloadHandler.data != null)
			{
				int num = LEEKLEJNHGE.downloadHandler.data.Length - CGLGLCFHPNG;
				CGLGLCFHPNG = LEEKLEJNHGE.downloadHandler.data.Length;
				MPPFCMCKEIN mPPFCMCKEIN = MPPFCMCKEIN.CPHAJOBJLKL();
				mPPFCMCKEIN.KIHBECLLEMO = (uint)(LEEKLEJNHGE.downloadProgress * 100f);
				mPPFCMCKEIN.FBJFCGMJFHK = (int)((float)num / Time.deltaTime / 1024f);
				PCBGMCLAAKN?.Invoke(this, mPPFCMCKEIN);
				global::CBJBMMNFNCJ<MPPFCMCKEIN>.ReleaseGlobal(mPPFCMCKEIN);
			}
		}
		else if (LEEKLEJNHGE.downloadHandler.isDone)
		{
			CGLGLCFHPNG = LEEKLEJNHGE.downloadHandler.data.Length;
			MFFNEKLJLGA mFFNEKLJLGA = MFFNEKLJLGA.CPHAJOBJLKL(LEEKLEJNHGE.downloadHandler.data);
			GMDFGCOKKLG?.Invoke(this, mFFNEKLJLGA);
			global::CBJBMMNFNCJ<MFFNEKLJLGA>.ReleaseGlobal(mFFNEKLJLGA);
		}
	}

	public override void KNENHEMPCIB(string JMOINLNKJOK, byte[] MMJFFFDOFFC, object LCHDHKPOFMB)
	{
		if (GMDFGCOKKLG == null || PABDOECKEFC == null)
		{
			LoggerHelper.Error("Web request agent helper handler is invalid.");
			return;
		}
		LEEKLEJNHGE = UnityWebRequest.Post(JMOINLNKJOK, Encoding.UTF8.GetString(MMJFFFDOFFC));
		LEEKLEJNHGE.SendWebRequest();
	}

	public void Dispose()
	{
		FKBEHNIDJED(IHBJCAIGINM: true);
		GC.SuppressFinalize(this);
	}

	public override void Reset()
	{
		if (LEEKLEJNHGE != null)
		{
			LEEKLEJNHGE.Dispose();
			LEEKLEJNHGE = null;
		}
	}

	protected virtual void FKBEHNIDJED(bool IHBJCAIGINM)
	{
		if (!LOALNFOHCMF)
		{
			if (IHBJCAIGINM && LEEKLEJNHGE != null)
			{
				LEEKLEJNHGE.Dispose();
				LEEKLEJNHGE = null;
			}
			LOALNFOHCMF = true;
		}
	}

	public override void KNENHEMPCIB(string JMOINLNKJOK, object LCHDHKPOFMB)
	{
		if (GMDFGCOKKLG == null || PABDOECKEFC == null)
		{
			LoggerHelper.Error("Web request agent helper handler is invalid.");
			return;
		}
		FKLEMFKFEJO fKLEMFKFEJO = LCHDHKPOFMB as FKLEMFKFEJO;
		if (fKLEMFKFEJO?.DIPLOGLILFJ == null)
		{
			LEEKLEJNHGE = UnityWebRequest.Get(JMOINLNKJOK);
		}
		else
		{
			LEEKLEJNHGE = UnityWebRequest.Post(JMOINLNKJOK, fKLEMFKFEJO.DIPLOGLILFJ);
		}
		CGLGLCFHPNG = 0;
		LEEKLEJNHGE.SendWebRequest();
	}
}
