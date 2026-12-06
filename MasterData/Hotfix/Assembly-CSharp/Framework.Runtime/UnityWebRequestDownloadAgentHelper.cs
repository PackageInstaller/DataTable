using System;
using LogEngine;
using UnityEngine.Networking;

namespace Framework.Runtime;

public class UnityWebRequestDownloadAgentHelper : DownloadAgentHelperBase, IDisposable
{
	private sealed class PIHGCEKGIDJ : DownloadHandlerScript
	{
		private readonly UnityWebRequestDownloadAgentHelper OGAHJJLDFAI;

		private ulong OEBNPEKMOBN;

		private ulong IEJDHPBFHLN;

		public PIHGCEKGIDJ(UnityWebRequestDownloadAgentHelper AGFOOEIJDHF)
			: base(AGFOOEIJDHF.HHPCFFGGHIF)
		{
			IEJDHPBFHLN = 0uL;
			OEBNPEKMOBN = 0uL;
			OGAHJJLDFAI = AGFOOEIJDHF;
		}

		protected override void ReceiveContentLengthHeader(ulong DPPMPPJMFKI)
		{
			OEBNPEKMOBN = DPPMPPJMFKI;
			if (OGAHJJLDFAI != null && OGAHJJLDFAI.LEEKLEJNHGE != null)
			{
				OIIOOCLPNGE e = OIIOOCLPNGE.CPHAJOBJLKL(DPPMPPJMFKI);
				OGAHJJLDFAI.PLPFGANANHI(this, e);
			}
			base.ReceiveContentLengthHeader(DPPMPPJMFKI);
		}

		protected override bool ReceiveData(byte[] DMLAAAJAFLL, int FEDPHEGPKGJ)
		{
			if (OGAHJJLDFAI != null && OGAHJJLDFAI.LEEKLEJNHGE != null && FEDPHEGPKGJ > 0)
			{
				OCJLJOOBCMH oCJLJOOBCMH = OCJLJOOBCMH.CPHAJOBJLKL(DMLAAAJAFLL, 0, FEDPHEGPKGJ);
				oCJLJOOBCMH.KIHBECLLEMO = (int)(GetProgress() * 100f);
				OGAHJJLDFAI.AHBEJGLAJIL(this, oCJLJOOBCMH);
				global::CBJBMMNFNCJ<OCJLJOOBCMH>.ReleaseGlobal(oCJLJOOBCMH);
				PHJLEMOKLFM pHJLEMOKLFM = PHJLEMOKLFM.CPHAJOBJLKL(FEDPHEGPKGJ, (int)(GetProgress() * 100f));
				OGAHJJLDFAI.OBOEDEJICCE(this, pHJLEMOKLFM);
				global::CBJBMMNFNCJ<PHJLEMOKLFM>.ReleaseGlobal(pHJLEMOKLFM);
			}
			IEJDHPBFHLN += (ulong)FEDPHEGPKGJ;
			return base.ReceiveData(DMLAAAJAFLL, FEDPHEGPKGJ);
		}

		protected override float GetProgress()
		{
			if (OEBNPEKMOBN == 0L)
			{
				return 1f;
			}
			if (OEBNPEKMOBN == IEJDHPBFHLN)
			{
				return 1f;
			}
			if (OEBNPEKMOBN != 0L)
			{
				return (float)IEJDHPBFHLN * 1f / (float)OEBNPEKMOBN;
			}
			return 0f;
		}
	}

	private const int AAHPPOKGHIH = 4096;

	private readonly byte[] HHPCFFGGHIF = new byte[4096];

	private UnityWebRequest LEEKLEJNHGE;

	private bool LOALNFOHCMF;

	private EventHandler<OCJLJOOBCMH> AHBEJGLAJIL;

	private EventHandler<PHJLEMOKLFM> OBOEDEJICCE;

	private EventHandler<IGMJLBGCOEB> EGIDJGAKHDA;

	private EventHandler<KLHLLJHNCOG> CHBLEMCGHEA;

	private EventHandler<OIIOOCLPNGE> PLPFGANANHI;

	public override event EventHandler<OCJLJOOBCMH> IMFEFNAGION
	{
		add
		{
			AHBEJGLAJIL = (EventHandler<OCJLJOOBCMH>)Delegate.Combine(AHBEJGLAJIL, value);
		}
		remove
		{
			AHBEJGLAJIL = (EventHandler<OCJLJOOBCMH>)Delegate.Remove(AHBEJGLAJIL, value);
		}
	}

	public override event EventHandler<PHJLEMOKLFM> EDDCKLJMIFH
	{
		add
		{
			OBOEDEJICCE = (EventHandler<PHJLEMOKLFM>)Delegate.Combine(OBOEDEJICCE, value);
		}
		remove
		{
			OBOEDEJICCE = (EventHandler<PHJLEMOKLFM>)Delegate.Remove(OBOEDEJICCE, value);
		}
	}

	public override event EventHandler<IGMJLBGCOEB> IJDBEALOHKD
	{
		add
		{
			EGIDJGAKHDA = (EventHandler<IGMJLBGCOEB>)Delegate.Combine(EGIDJGAKHDA, value);
		}
		remove
		{
			EGIDJGAKHDA = (EventHandler<IGMJLBGCOEB>)Delegate.Remove(EGIDJGAKHDA, value);
		}
	}

	public override event EventHandler<KLHLLJHNCOG> EEMDLLJNNNE
	{
		add
		{
			CHBLEMCGHEA = (EventHandler<KLHLLJHNCOG>)Delegate.Combine(CHBLEMCGHEA, value);
		}
		remove
		{
			CHBLEMCGHEA = (EventHandler<KLHLLJHNCOG>)Delegate.Remove(CHBLEMCGHEA, value);
		}
	}

	public override event EventHandler<OIIOOCLPNGE> LOAFKJHILJH
	{
		add
		{
			PLPFGANANHI = (EventHandler<OIIOOCLPNGE>)Delegate.Combine(PLPFGANANHI, value);
		}
		remove
		{
			PLPFGANANHI = (EventHandler<OIIOOCLPNGE>)Delegate.Remove(PLPFGANANHI, value);
		}
	}

	public override void GAOJNBHMPMH(string BACMMHGFDBC, long LBMBKJEJAMC, object LCHDHKPOFMB)
	{
		if (AHBEJGLAJIL == null || OBOEDEJICCE == null || EGIDJGAKHDA == null || CHBLEMCGHEA == null)
		{
			LoggerHelper.Error("Download agent helper handler is invalid.");
			return;
		}
		LEEKLEJNHGE = new UnityWebRequest(BACMMHGFDBC);
		LEEKLEJNHGE.SetRequestHeader("Range", $"bytes={LBMBKJEJAMC}-");
		LEEKLEJNHGE.downloadHandler = new PIHGCEKGIDJ(this);
		LEEKLEJNHGE.SendWebRequest();
	}

	public override void Reset()
	{
		if (LEEKLEJNHGE != null)
		{
			LEEKLEJNHGE.Abort();
			LEEKLEJNHGE.Dispose();
			LEEKLEJNHGE = null;
		}
		Array.Clear(HHPCFFGGHIF, 0, 4096);
	}

	public void Dispose()
	{
		FKBEHNIDJED(IHBJCAIGINM: true);
		GC.SuppressFinalize(this);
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

	public override void GAOJNBHMPMH(string BACMMHGFDBC, object LCHDHKPOFMB)
	{
		if (AHBEJGLAJIL == null || OBOEDEJICCE == null || EGIDJGAKHDA == null || CHBLEMCGHEA == null)
		{
			LoggerHelper.Error("Download agent helper handler is invalid.");
			return;
		}
		LEEKLEJNHGE = new UnityWebRequest(BACMMHGFDBC);
		LEEKLEJNHGE.downloadHandler = new PIHGCEKGIDJ(this);
		LEEKLEJNHGE.SendWebRequest();
	}

	public override void GAOJNBHMPMH(string BACMMHGFDBC, long LBMBKJEJAMC, long BDMOIAEEAGD, object LCHDHKPOFMB)
	{
		if (AHBEJGLAJIL == null || OBOEDEJICCE == null || EGIDJGAKHDA == null || CHBLEMCGHEA == null)
		{
			LoggerHelper.Error("Download agent helper handler is invalid.");
			return;
		}
		LEEKLEJNHGE = new UnityWebRequest(BACMMHGFDBC);
		LEEKLEJNHGE.SetRequestHeader("Range", $"bytes={LBMBKJEJAMC}-{BDMOIAEEAGD}");
		LEEKLEJNHGE.downloadHandler = new PIHGCEKGIDJ(this);
		LEEKLEJNHGE.SendWebRequest();
	}

	private void Update()
	{
		if (LEEKLEJNHGE != null && LEEKLEJNHGE.isDone)
		{
			if (LEEKLEJNHGE.isNetworkError || LEEKLEJNHGE.isHttpError)
			{
				KLHLLJHNCOG kLHLLJHNCOG = KLHLLJHNCOG.CPHAJOBJLKL(LEEKLEJNHGE.responseCode == 416, LEEKLEJNHGE.error);
				CHBLEMCGHEA(this, kLHLLJHNCOG);
				global::CBJBMMNFNCJ<KLHLLJHNCOG>.ReleaseGlobal(kLHLLJHNCOG);
			}
			else
			{
				IGMJLBGCOEB iGMJLBGCOEB = IGMJLBGCOEB.CPHAJOBJLKL((long)LEEKLEJNHGE.downloadedBytes);
				EGIDJGAKHDA(this, iGMJLBGCOEB);
				global::CBJBMMNFNCJ<IGMJLBGCOEB>.ReleaseGlobal(iGMJLBGCOEB);
			}
		}
	}
}
