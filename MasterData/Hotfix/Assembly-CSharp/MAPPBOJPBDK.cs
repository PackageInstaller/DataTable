using System;
using System.Collections.Generic;

internal sealed class MAPPBOJPBDK<T> where T : LLNJBIELAPC, new()
{
	private sealed class EBGPHANEKFH : MHENBDMLMAE
	{
		private object DGPCCCIHILA;

		private T APHNEIMAKLL;

		public object PGLIFEADPLM => DGPCCCIHILA;

		public T OMJLKPKICJC => APHNEIMAKLL;

		public void Clear()
		{
			DGPCCCIHILA = null;
			APHNEIMAKLL = null;
		}

		public static EBGPHANEKFH CPHAJOBJLKL(object KLEKEKBHFIK, T ILCDDLDDHCM)
		{
			EBGPHANEKFH eBGPHANEKFH = global::CBJBMMNFNCJ<EBGPHANEKFH>.BPNNBLKPKGL();
			eBGPHANEKFH.DGPCCCIHILA = KLEKEKBHFIK;
			eBGPHANEKFH.APHNEIMAKLL = ILCDDLDDHCM;
			return eBGPHANEKFH;
		}

		public EBGPHANEKFH()
		{
			DGPCCCIHILA = null;
			APHNEIMAKLL = null;
		}
	}

	private readonly global::GKAJPPMJAOM<int, EventHandler<T>> DJIAGNJADAL;

	private readonly Queue<EBGPHANEKFH> CEAIHOFKPCB;

	private readonly Dictionary<object, LinkedListNode<EventHandler<T>>> CGAEJBMLFMI;

	private readonly Dictionary<object, LinkedListNode<EventHandler<T>>> GFCEJDOCFCD;

	private readonly DIJKNNNLPCI BPGFAFDNGGP;

	private EventHandler<T> OEGDENEPOAH;

	public int JDENEOGNDAK => DJIAGNJADAL.PLOJGEPEHHL;

	public int BCGFPADDGJM => CEAIHOFKPCB.Count;

	public void JFBKJIEIOFE(object KLEKEKBHFIK, T ILCDDLDDHCM)
	{
		if (ILCDDLDDHCM == null)
		{
			throw new Exception("Event is invalid.");
		}
		CFJOGLCOHPD(KLEKEKBHFIK, ILCDDLDDHCM);
	}

	private void CFJOGLCOHPD(object KLEKEKBHFIK, T ILCDDLDDHCM)
	{
		bool flag = false;
		global::IBIIKBCBDBP<EventHandler<T>> FMDDONDECMJ = default;
		if (DJIAGNJADAL.PJLPKNLMIEL(ILCDDLDDHCM.BJHIGAPDGBP, out FMDDONDECMJ))
		{
			LinkedListNode<EventHandler<T>> linkedListNode = FMDDONDECMJ.AMIMBJODCHH;
			while (linkedListNode != null && linkedListNode != FMDDONDECMJ.DIMDHAFHFKC)
			{
				CGAEJBMLFMI.set_Item((object)ILCDDLDDHCM, (linkedListNode.Next != FMDDONDECMJ.DIMDHAFHFKC) ? linkedListNode.Next : null);
				linkedListNode.Value(KLEKEKBHFIK, ILCDDLDDHCM);
				linkedListNode = CGAEJBMLFMI.get_Item((object)ILCDDLDDHCM);
			}
			CGAEJBMLFMI.Remove(ILCDDLDDHCM);
		}
		else if (OEGDENEPOAH != null)
		{
			OEGDENEPOAH(KLEKEKBHFIK, ILCDDLDDHCM);
		}
		else if ((BPGFAFDNGGP & DIJKNNNLPCI.AllowNoHandler) == 0)
		{
			flag = true;
		}
		JNIOMFNJBID.EJCOJJOOHFG(ILCDDLDDHCM);
		if (flag)
		{
			throw new Exception($"Event '{ILCDDLDDHCM.BJHIGAPDGBP}' not allow no handler.");
		}
	}

	public void KDJGOAOGOLM()
	{
		NIJCKENBIHJ();
		DJIAGNJADAL.NIJCKENBIHJ();
		CGAEJBMLFMI.Clear();
		GFCEJDOCFCD.Clear();
		OEGDENEPOAH = null;
	}

	public MAPPBOJPBDK(DIJKNNNLPCI GDOKHMHOCKH)
	{
		DJIAGNJADAL = new global::GKAJPPMJAOM<int, EventHandler<T>>();
		CEAIHOFKPCB = new Queue<EBGPHANEKFH>();
		CGAEJBMLFMI = new Dictionary<object, LinkedListNode<EventHandler<T>>>();
		GFCEJDOCFCD = new Dictionary<object, LinkedListNode<EventHandler<T>>>();
		BPGFAFDNGGP = GDOKHMHOCKH;
		OEGDENEPOAH = null;
	}

	public void NIJCKENBIHJ()
	{
		lock (CEAIHOFKPCB)
		{
			CEAIHOFKPCB.Clear();
		}
	}

	public void CDAEAHCKCOP(EventHandler<T> BKAAJALFCPE)
	{
		OEGDENEPOAH = BKAAJALFCPE;
	}

	public void CIEOCHGBBEO(int IHCHOJFOAAJ, EventHandler<T> BKAAJALFCPE)
	{
		if (BKAAJALFCPE == null)
		{
			throw new Exception("Event handler is invalid.");
		}
		if (CGAEJBMLFMI.Count > 0)
		{
			foreach (KeyValuePair<object, LinkedListNode<EventHandler<T>>> item in CGAEJBMLFMI)
			{
				if (item.Value != null && item.Value.Value == BKAAJALFCPE)
				{
					GFCEJDOCFCD.Add(item.Key, item.Value.Next);
				}
			}
			if (GFCEJDOCFCD.Count > 0)
			{
				foreach (KeyValuePair<object, LinkedListNode<EventHandler<T>>> item2 in GFCEJDOCFCD)
				{
					CGAEJBMLFMI.set_Item(item2.Key, item2.Value);
				}
				GFCEJDOCFCD.Clear();
			}
		}
		if (!DJIAGNJADAL.BPHECINOEEH(IHCHOJFOAAJ, BKAAJALFCPE))
		{
			throw new Exception($"Event '{IHCHOJFOAAJ}' not exists specified handler.");
		}
	}

	public int PLOJGEPEHHL(int IHCHOJFOAAJ)
	{
		global::IBIIKBCBDBP<EventHandler<T>> FMDDONDECMJ = default;
		if (DJIAGNJADAL.PJLPKNLMIEL(IHCHOJFOAAJ, out FMDDONDECMJ))
		{
			return FMDDONDECMJ.PLOJGEPEHHL;
		}
		return 0;
	}

	public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		lock (CEAIHOFKPCB)
		{
			while (CEAIHOFKPCB.Count > 0)
			{
				EBGPHANEKFH eBGPHANEKFH = CEAIHOFKPCB.Dequeue();
				CFJOGLCOHPD(eBGPHANEKFH.PGLIFEADPLM, eBGPHANEKFH.OMJLKPKICJC);
				global::CBJBMMNFNCJ<EBGPHANEKFH>.ReleaseGlobal(eBGPHANEKFH);
			}
		}
	}

	public bool BKOOEELFODE(int IHCHOJFOAAJ, EventHandler<T> BKAAJALFCPE)
	{
		if (BKAAJALFCPE == null)
		{
			throw new Exception("Event handler is invalid.");
		}
		return DJIAGNJADAL.IFJABGMAMOB(IHCHOJFOAAJ, BKAAJALFCPE);
	}

	public void MGKGKLHBNBM(object KLEKEKBHFIK, T ILCDDLDDHCM)
	{
		if (ILCDDLDDHCM == null)
		{
			throw new Exception("Event is invalid.");
		}
		EBGPHANEKFH item = EBGPHANEKFH.CPHAJOBJLKL(KLEKEKBHFIK, ILCDDLDDHCM);
		lock (CEAIHOFKPCB)
		{
			CEAIHOFKPCB.Enqueue(item);
		}
	}

	public void EEIPOPIDPGA(int IHCHOJFOAAJ, EventHandler<T> BKAAJALFCPE)
	{
		if (BKAAJALFCPE == null)
		{
			throw new Exception("Event handler is invalid.");
		}
		if (!DJIAGNJADAL.IFJABGMAMOB(IHCHOJFOAAJ))
		{
			DJIAGNJADAL.LDLOOKIHCMO(IHCHOJFOAAJ, BKAAJALFCPE);
			return;
		}
		if ((BPGFAFDNGGP & DIJKNNNLPCI.AllowMultiHandler) != DIJKNNNLPCI.AllowMultiHandler)
		{
			throw new Exception($"Event '{IHCHOJFOAAJ}' not allow multi handler.");
		}
		if ((BPGFAFDNGGP & DIJKNNNLPCI.AllowDuplicateHandler) != DIJKNNNLPCI.AllowDuplicateHandler && BKOOEELFODE(IHCHOJFOAAJ, BKAAJALFCPE))
		{
			throw new Exception($"Event '{IHCHOJFOAAJ}' not allow duplicate handler.");
		}
		DJIAGNJADAL.LDLOOKIHCMO(IHCHOJFOAAJ, BKAAJALFCPE);
	}
}
