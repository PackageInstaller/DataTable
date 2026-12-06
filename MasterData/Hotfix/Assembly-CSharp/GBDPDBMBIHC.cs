using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

public class GBDPDBMBIHC
{
	private class GMBJBMGKONL : MHENBDMLMAE
	{
		public string KMJFHKHIHJC;

		private readonly byte[] NOEFAMMNMFD = new byte[1024];

		private MPMPHOOPMFP KIOHHMACDFC;

		private MD5CryptoServiceProvider KADDIPDMLEG = new MD5CryptoServiceProvider();

		private GBDPDBMBIHC JKENNFEHHCF;

		public void LPGHBBNLIFA(GBDPDBMBIHC BEINECJEPML, MPMPHOOPMFP ABPEFOGDPBE)
		{
			KIOHHMACDFC = ABPEFOGDPBE;
			JKENNFEHHCF = BEINECJEPML;
		}

		public void Clear()
		{
			KMJFHKHIHJC = null;
			KIOHHMACDFC = default;
			JKENNFEHHCF = null;
			Array.Clear(NOEFAMMNMFD, 0, NOEFAMMNMFD.Length);
		}

		public void HEDCMEFGMLE(object DCNCKLOKFJM)
		{
			using FileStream inputStream = File.OpenRead(KIOHHMACDFC.CLHLDHJBMIK.GOKPNPOEGEA);
			string text = BitConverter.ToString(KADDIPDMLEG.ComputeHash(inputStream));
			KMJFHKHIHJC = text.Replace("-", "");
			JKENNFEHHCF.JMEHBPKAECB(this, KIOHHMACDFC);
		}
	}

	private readonly Dictionary<string, MPMPHOOPMFP> CHCMHIOIOBD = new Dictionary<string, MPMPHOOPMFP>();

	private readonly List<MPMPHOOPMFP> GEDGHHIEFLM = new List<MPMPHOOPMFP>();

	private readonly global::CBJBMMNFNCJ<GMBJBMGKONL> GAAKNFDDCID = new global::CBJBMMNFNCJ<GMBJBMGKONL>(8);

	public void ADGGLKKKMBD(MPMPHOOPMFP ABPEFOGDPBE)
	{
		lock (CHCMHIOIOBD)
		{
			CHCMHIOIOBD.Add(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC, ABPEFOGDPBE);
			GMBJBMGKONL gMBJBMGKONL = GAAKNFDDCID.KIOMHMGBHLJ();
			gMBJBMGKONL.LPGHBBNLIFA(this, ABPEFOGDPBE);
			ThreadPool.QueueUserWorkItem(gMBJBMGKONL.HEDCMEFGMLE);
		}
	}

	private void JMEHBPKAECB(MHENBDMLMAE KPIIFNPNNOD, MPMPHOOPMFP ABPEFOGDPBE)
	{
		lock (CHCMHIOIOBD)
		{
			lock (GEDGHHIEFLM)
			{
				GMBJBMGKONL gMBJBMGKONL = (GMBJBMGKONL)KPIIFNPNNOD;
				CHCMHIOIOBD.Remove(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC);
				MPMPHOOPMFP item = ABPEFOGDPBE;
				item.DHJJFJMHEAJ = gMBJBMGKONL.KMJFHKHIHJC;
				GEDGHHIEFLM.Add(item);
				GAAKNFDDCID.GCOIBHGFMOC(gMBJBMGKONL);
			}
		}
	}

	public bool ACICCCDGLIF()
	{
		lock (CHCMHIOIOBD)
		{
			lock (GEDGHHIEFLM)
			{
				return CHCMHIOIOBD.Count == 0 && GEDGHHIEFLM.Count == 0;
			}
		}
	}

	public void KOBMOFCIPGB(List<MPMPHOOPMFP> EKHEGHBFPLO)
	{
		lock (CHCMHIOIOBD)
		{
			lock (GEDGHHIEFLM)
			{
				EKHEGHBFPLO.AddRange(GEDGHHIEFLM);
				GEDGHHIEFLM.Clear();
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		lock (CHCMHIOIOBD)
		{
			lock (GEDGHHIEFLM)
			{
				CHCMHIOIOBD.Clear();
				GEDGHHIEFLM.Clear();
			}
		}
	}
}
