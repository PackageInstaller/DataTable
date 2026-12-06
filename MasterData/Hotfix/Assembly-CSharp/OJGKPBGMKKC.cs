using System;
using System.Collections.Generic;

public class OJGKPBGMKKC
{
	private Dictionary<IntPtr, WeakReference> OIMECIAJCDN = new Dictionary<IntPtr, WeakReference>();

	private IntPtr IOKHANGJGEH;

	private BOBHLFMFMNG LKGMFDDEGIA;

	public static OJGKPBGMKKC IMEHFOJFKKB => OFHNDDCDCBL.PNINNEGPDHM;

	public void LDLOOKIHCMO(IntPtr KAMIBMCMPJA, BOBHLFMFMNG AMAAGLKOCEL)
	{
		lock (this)
		{
			LKGMFDDEGIA = AMAAGLKOCEL;
			IntPtr key = (IOKHANGJGEH = HPOICJENMAH.BEAEOBMCBCD(KAMIBMCMPJA));
			OIMECIAJCDN.Add(key, new WeakReference(AMAAGLKOCEL));
		}
	}

	public void BPHECINOEEH(IntPtr KAMIBMCMPJA)
	{
		lock (this)
		{
			IntPtr intPtr = HPOICJENMAH.BEAEOBMCBCD(KAMIBMCMPJA);
			if (OIMECIAJCDN.ContainsKey(intPtr))
			{
				if (IOKHANGJGEH == intPtr)
				{
					IOKHANGJGEH = default;
					LKGMFDDEGIA = null;
				}
				OIMECIAJCDN.Remove(intPtr);
			}
		}
	}

	public BOBHLFMFMNG JICBBPKPFFC(IntPtr KAMIBMCMPJA)
	{
		lock (this)
		{
			IntPtr intPtr = HPOICJENMAH.BEAEOBMCBCD(KAMIBMCMPJA);
			if (IOKHANGJGEH == intPtr)
			{
				return LKGMFDDEGIA;
			}
			if (OIMECIAJCDN.ContainsKey(intPtr))
			{
				IOKHANGJGEH = intPtr;
				LKGMFDDEGIA = OIMECIAJCDN.get_Item(intPtr).Target as BOBHLFMFMNG;
				return LKGMFDDEGIA;
			}
			return null;
		}
	}
}
