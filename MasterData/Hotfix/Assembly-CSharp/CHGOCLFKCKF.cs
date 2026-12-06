using System;
using System.Collections.Generic;
using System.Reflection;

public class CHGOCLFKCKF
{
	private string AOIIMBHJNBI;

	private List<ANIDPMKMELE> HECCJCGNCKD;

	private ANIDPMKMELE EKNBBGNGIKH;

	private bool OMKLOMIIOJM;

	public CHGOCLFKCKF(string AOIIMBHJNBI, object FILANFIPDHO, bool OMKLOMIIOJM)
	{
		this.AOIIMBHJNBI = AOIIMBHJNBI;
		HECCJCGNCKD = FILANFIPDHO as List<ANIDPMKMELE>;
		EKNBBGNGIKH = FILANFIPDHO as ANIDPMKMELE;
		this.OMKLOMIIOJM = OMKLOMIIOJM;
	}

	public int NBEIDALGGAH(IntPtr KAMIBMCMPJA)
	{
		try
		{
			if (EKNBBGNGIKH != null)
			{
				if (!EKNBBGNGIKH.EACFDHDEIGI && !OMKLOMIIOJM)
				{
					return EKNBBGNGIKH.NBEIDALGGAH(KAMIBMCMPJA);
				}
				if (EKNBBGNGIKH.BKOOEELFODE(KAMIBMCMPJA))
				{
					return EKNBBGNGIKH.NBEIDALGGAH(KAMIBMCMPJA);
				}
			}
			if (HECCJCGNCKD != null)
			{
				foreach (ANIDPMKMELE item in HECCJCGNCKD)
				{
					if (item.BKOOEELFODE(KAMIBMCMPJA))
					{
						return item.NBEIDALGGAH(KAMIBMCMPJA);
					}
				}
			}
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "invalid arguments to " + AOIIMBHJNBI);
		}
		catch (TargetInvocationException ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception:" + ex.InnerException.Message + ",stack:" + ex.InnerException.StackTrace);
		}
		catch (Exception ex2)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception:" + ex2.Message + ",stack:" + ex2.StackTrace);
		}
	}
}
