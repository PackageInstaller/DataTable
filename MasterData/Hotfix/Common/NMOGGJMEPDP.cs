public static class NMOGGJMEPDP
{
	public static float KFHNBLBDDAA(float GIANBBJADPH)
	{
		if (GIANBBJADPH < 0.5f)
		{
			return PPBKOHIJJFE(GIANBBJADPH * 2f) * 0.5f;
		}
		return ABMCIOPHBBM(GIANBBJADPH * 2f - 1f) * 0.5f + 0.5f;
	}

	public static float FADMEBMJPDF(float GIANBBJADPH)
	{
		if (GIANBBJADPH < 0.5f)
		{
			return -0.5f * CGEMHMDNGBH.JNKBKNIMNED(2f, -20f * GIANBBJADPH) + 0.5f;
		}
		return 0.5f * CGEMHMDNGBH.JNKBKNIMNED(2f, 10f * (2f * GIANBBJADPH - 2f)) + 0.5f;
	}

	public static float JOGGMAMJJEK(float GIANBBJADPH)
	{
		return CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH, 3f);
	}

	public static float DDFBMPPAHBA(float GIANBBJADPH)
	{
		if (GIANBBJADPH < 0.5f)
		{
			return 0.5f * CGEMHMDNGBH.GKIGLBAEGCI(GIANBBJADPH * 3.141593f);
		}
		return -0.5f * CGEMHMDNGBH.EPKHNKHGELH((GIANBBJADPH - 0.5f) * 3.141593f) + 1f;
	}

	public static float BFKIHPNMPCI(float GIANBBJADPH)
	{
		if (GIANBBJADPH < 0.5f)
		{
			return ABMCIOPHBBM(GIANBBJADPH * 2f) * 0.5f;
		}
		return PPBKOHIJJFE(GIANBBJADPH * 2f - 1f) * 0.5f + 0.5f;
	}

	public static float ONAOCOMCMDD(float GIANBBJADPH)
	{
		return GIANBBJADPH * GIANBBJADPH;
	}

	public static float MOIBHFLHFKI(float GIANBBJADPH)
	{
		if ((GIANBBJADPH *= 2f) < 1f)
		{
			return 0.5f * CGEMHMDNGBH.GKIGLBAEGCI(0.5f * GIANBBJADPH * 3.141593f);
		}
		return -0.5f * (CGEMHMDNGBH.EPKHNKHGELH(0.5f * (GIANBBJADPH - 1f) * 3.141593f) - 2f);
	}

	public static float FKCBJJPHAAD(float GIANBBJADPH)
	{
		_ = 0.5f;
		return 0.5f * CGEMHMDNGBH.JNKBKNIMNED(2f * GIANBBJADPH - 1f, 5f) + 0.5f;
	}

	public static float HAIODNHNEAP(float GIANBBJADPH)
	{
		if ((GIANBBJADPH = 2f * GIANBBJADPH - 1f) < 0f)
		{
			return 0.5f * GIANBBJADPH * GIANBBJADPH * (2.70158f * GIANBBJADPH + 1.70158f) + 0.5f;
		}
		return 0.5f * GIANBBJADPH * GIANBBJADPH * (2.70158f * GIANBBJADPH - 1.70158f) + 0.5f;
	}

	public static float CKFOOMHHDED(float GIANBBJADPH)
	{
		if ((GIANBBJADPH = 2f * GIANBBJADPH - 1f) < 0f)
		{
			return 0.5f * CGEMHMDNGBH.JNKBKNIMNED(2f, 10f * GIANBBJADPH);
		}
		return 0.5f * (0f - CGEMHMDNGBH.JNKBKNIMNED(2f, -10f * GIANBBJADPH) + 2f);
	}

	public static float OGHAJCKFHOH(float GIANBBJADPH)
	{
		if (GIANBBJADPH <= 0f)
		{
			return 0f;
		}
		if (GIANBBJADPH >= 1f)
		{
			return 1f;
		}
		if ((GIANBBJADPH = 2f * GIANBBJADPH - 1f) < 0f)
		{
			return 0.5f * CGEMHMDNGBH.FDDEMIGPCKK(1f - GIANBBJADPH * GIANBBJADPH);
		}
		return -0.5f * (CGEMHMDNGBH.FDDEMIGPCKK(1f - GIANBBJADPH * GIANBBJADPH) - 1f) + 0.5f;
	}

	public static float EANKMMOLKOA(float GIANBBJADPH)
	{
		if (GIANBBJADPH < 0.5f)
		{
			return 0.5f * CGEMHMDNGBH.JNKBKNIMNED(2f * GIANBBJADPH, 5f);
		}
		return 0.5f * CGEMHMDNGBH.JNKBKNIMNED(2f * GIANBBJADPH - 2f, 5f) + 1f;
	}

	public static float OOHPMCDKBCA(float GIANBBJADPH)
	{
		return GIANBBJADPH * GIANBBJADPH * (2.70158f * GIANBBJADPH - 1.70158f);
	}

	public static float MDPAEEALCPA(DLKCFCPAFPC PAPJDGEPNMB, float GIANBBJADPH)
	{
		return PAPJDGEPNMB switch
		{
			DLKCFCPAFPC.linear => GIANBBJADPH, 
			DLKCFCPAFPC.easeInBack => OOHPMCDKBCA(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutBack => DPBNJJMILIE(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutBack => GLHCBKFDFHB(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInBack => HAIODNHNEAP(GIANBBJADPH), 
			DLKCFCPAFPC.easeInBounce => ABMCIOPHBBM(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutBounce => PPBKOHIJJFE(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutBounce => BFKIHPNMPCI(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInBounce => KFHNBLBDDAA(GIANBBJADPH), 
			DLKCFCPAFPC.easeInElastic => HPIGDCGOMFC(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutElastic => GLFEODPGDFN(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutElastic => FMFODGAGBFC(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInElastic => KMPNHMHBMJI(GIANBBJADPH), 
			DLKCFCPAFPC.easeInCirc => CMONBOFGELL(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutCirc => EONGJHLFKFJ(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutCirc => LJKGGGFAIMO(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInCirc => OGHAJCKFHOH(GIANBBJADPH), 
			DLKCFCPAFPC.easeInExpo => HGOBPFFIPOP(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutExpo => FMKODGDBAHP(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutExpo => CKFOOMHHDED(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInExpo => FADMEBMJPDF(GIANBBJADPH), 
			DLKCFCPAFPC.easeInQuint => EOCPNOJEAHJ(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutQuint => KFNMNOCPMFN(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutQuint => EANKMMOLKOA(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInQuint => FKCBJJPHAAD(GIANBBJADPH), 
			DLKCFCPAFPC.easeInQuart => BHFKPJFAKGE(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutQuart => GOJEAHDMKHK(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutQuart => DFMPEDDHDAD(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInQuart => GEPNEHCLKAJ(GIANBBJADPH), 
			DLKCFCPAFPC.easeInCubic => JOGGMAMJJEK(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutCubic => OEAEKIHOEPM(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutCubic => OBHPLAPFFMC(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInCubic => ECNPEPGPEEI(GIANBBJADPH), 
			DLKCFCPAFPC.easeInQuad => ONAOCOMCMDD(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutQuad => NFHLCNPONHF(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutQuad => BAFOHMCLCLK(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInQuad => HAJOAABFAGA(GIANBBJADPH), 
			DLKCFCPAFPC.easeInSine => PDBCKBBEFJB(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutSine => EONLMHGIMAN(GIANBBJADPH), 
			DLKCFCPAFPC.easeInOutSine => MOIBHFLHFKI(GIANBBJADPH), 
			DLKCFCPAFPC.easeOutInSine => DDFBMPPAHBA(GIANBBJADPH), 
			_ => GIANBBJADPH, 
		};
	}

	public static float EONGJHLFKFJ(float GIANBBJADPH)
	{
		if (GIANBBJADPH <= 0f)
		{
			return 0f;
		}
		if (GIANBBJADPH >= 1f)
		{
			return 1f;
		}
		return CGEMHMDNGBH.FDDEMIGPCKK(1f - --GIANBBJADPH * GIANBBJADPH);
	}

	public static float OEAEKIHOEPM(float GIANBBJADPH)
	{
		return CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH - 1f, 3f) + 1f;
	}

	public static float DFMPEDDHDAD(float GIANBBJADPH)
	{
		if ((GIANBBJADPH *= 2f) < 1f)
		{
			return 0.5f * CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH, 4f);
		}
		return -0.5f * CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH - 2f, 4f) + 1f;
	}

	public static float KMPNHMHBMJI(float GIANBBJADPH)
	{
		if (GIANBBJADPH <= 0f)
		{
			return 0f;
		}
		if (GIANBBJADPH >= 1f)
		{
			return 1f;
		}
		GIANBBJADPH *= 2f;
		if (GIANBBJADPH < 1f)
		{
			return 0.5f * (CGEMHMDNGBH.JNKBKNIMNED(2f, -10f * GIANBBJADPH) * CGEMHMDNGBH.GKIGLBAEGCI((GIANBBJADPH - 0.075f) * 6.283186f * 3.3333333f) + 1f);
		}
		return -0.5f * (CGEMHMDNGBH.JNKBKNIMNED(2f, 10f * (GIANBBJADPH -= 2f)) * CGEMHMDNGBH.GKIGLBAEGCI((GIANBBJADPH - 0.075f) * 6.283186f * 3.3333333f)) + 0.5f;
	}

	public static float PPBKOHIJJFE(float GIANBBJADPH)
	{
		if (GIANBBJADPH < 372f / 1023f)
		{
			return 7.5625f * GIANBBJADPH * GIANBBJADPH;
		}
		if (GIANBBJADPH < 744f / 1023f)
		{
			return 7.5625f * (GIANBBJADPH -= 558f / 1023f) * GIANBBJADPH + 0.75f;
		}
		if (GIANBBJADPH < 930f / 1023f)
		{
			return 7.5625f * (GIANBBJADPH -= 837f / 1023f) * GIANBBJADPH + 0.9375f;
		}
		return 7.5625f * (GIANBBJADPH -= 21f / 22f) * GIANBBJADPH + 63f / 64f;
	}

	public static float ABMCIOPHBBM(float GIANBBJADPH)
	{
		GIANBBJADPH = 1f - GIANBBJADPH;
		if (GIANBBJADPH < 372f / 1023f)
		{
			return 1f - 7.5625f * GIANBBJADPH * GIANBBJADPH;
		}
		if (GIANBBJADPH < 744f / 1023f)
		{
			return 1f - (7.5625f * (GIANBBJADPH -= 558f / 1023f) * GIANBBJADPH + 0.75f);
		}
		if (GIANBBJADPH < 930f / 1023f)
		{
			return 1f - (7.5625f * (GIANBBJADPH -= 837f / 1023f) * GIANBBJADPH + 0.9375f);
		}
		return 1f - (7.5625f * (GIANBBJADPH -= 21f / 22f) * GIANBBJADPH + 63f / 64f);
	}

	public static float ECNPEPGPEEI(float GIANBBJADPH)
	{
		if ((GIANBBJADPH = GIANBBJADPH * 2f - 1f) < 0f)
		{
			return 0.5f * (CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH, 3f) + 1f);
		}
		return 0.5f * CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH, 3f) + 0.5f;
	}

	public static float FMFODGAGBFC(float GIANBBJADPH)
	{
		if (GIANBBJADPH <= 0f)
		{
			return 0f;
		}
		if (GIANBBJADPH >= 1f)
		{
			return 1f;
		}
		GIANBBJADPH *= 2f;
		if (GIANBBJADPH < 1f)
		{
			return -0.5f * (CGEMHMDNGBH.JNKBKNIMNED(2f, 10f * --GIANBBJADPH) * CGEMHMDNGBH.GKIGLBAEGCI((GIANBBJADPH - 0.1125f) * 6.283186f * 2.2222223f));
		}
		return CGEMHMDNGBH.JNKBKNIMNED(2f, -10f * --GIANBBJADPH) * CGEMHMDNGBH.GKIGLBAEGCI((GIANBBJADPH - 0.1125f) * 6.283186f * 2.2222223f) * 0.5f + 1f;
	}

	public static float HAJOAABFAGA(float GIANBBJADPH)
	{
		if (GIANBBJADPH < 0.5f)
		{
			return (0f - GIANBBJADPH) * (2f * GIANBBJADPH - 2f);
		}
		return 0.5f * (GIANBBJADPH = GIANBBJADPH * 2f - 1f) * GIANBBJADPH + 0.5f;
	}

	public static float GLFEODPGDFN(float GIANBBJADPH)
	{
		if (GIANBBJADPH <= 0f)
		{
			return 0f;
		}
		if (GIANBBJADPH >= 1f)
		{
			return 1f;
		}
		return CGEMHMDNGBH.JNKBKNIMNED(2f, -10f * GIANBBJADPH) * CGEMHMDNGBH.GKIGLBAEGCI((GIANBBJADPH - 0.075f) * 6.283186f * 3.3333333f) + 1f;
	}

	public static float CMONBOFGELL(float GIANBBJADPH)
	{
		if (GIANBBJADPH <= 0f)
		{
			return 0f;
		}
		if (GIANBBJADPH >= 1f)
		{
			return 1f;
		}
		return 0f - (CGEMHMDNGBH.FDDEMIGPCKK(1f - GIANBBJADPH * GIANBBJADPH) - 1f);
	}

	public static float HPIGDCGOMFC(float GIANBBJADPH)
	{
		if (GIANBBJADPH <= 0f)
		{
			return 0f;
		}
		if (GIANBBJADPH >= 1f)
		{
			return 1f;
		}
		return 0f - CGEMHMDNGBH.JNKBKNIMNED(2f, 10f * --GIANBBJADPH) * CGEMHMDNGBH.GKIGLBAEGCI((GIANBBJADPH - 0.075f) * 6.283186f * 3.3333333f);
	}

	public static float GOJEAHDMKHK(float GIANBBJADPH)
	{
		return 0f - CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH - 1f, 4f) + 1f;
	}

	public static float BHFKPJFAKGE(float GIANBBJADPH)
	{
		return CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH, 4f);
	}

	public static float NFHLCNPONHF(float GIANBBJADPH)
	{
		return (0f - GIANBBJADPH) * (GIANBBJADPH - 2f);
	}

	public static float BAFOHMCLCLK(float GIANBBJADPH)
	{
		if ((GIANBBJADPH *= 2f) < 1f)
		{
			return 0.5f * GIANBBJADPH * GIANBBJADPH;
		}
		return -0.5f * ((GIANBBJADPH - 1f) * (GIANBBJADPH - 3f) - 1f);
	}

	public static float DPBNJJMILIE(float GIANBBJADPH)
	{
		return --GIANBBJADPH * GIANBBJADPH * (2.70158f * GIANBBJADPH + 1.70158f) + 1f;
	}

	public static float EONLMHGIMAN(float GIANBBJADPH)
	{
		return CGEMHMDNGBH.GKIGLBAEGCI(0.5f * GIANBBJADPH * 3.141593f);
	}

	public static float GLHCBKFDFHB(float GIANBBJADPH)
	{
		if ((GIANBBJADPH *= 2f) < 1f)
		{
			return 0.5f * (GIANBBJADPH * GIANBBJADPH * (2.70158f * GIANBBJADPH - 1.70158f));
		}
		return 0.5f * ((GIANBBJADPH -= 2f) * GIANBBJADPH * (2.70158f * GIANBBJADPH + 1.70158f)) + 1f;
	}

	public static float LJKGGGFAIMO(float GIANBBJADPH)
	{
		if (GIANBBJADPH <= 0f)
		{
			return 0f;
		}
		if (GIANBBJADPH >= 1f)
		{
			return 1f;
		}
		if ((GIANBBJADPH *= 2f) < 1f)
		{
			return -0.5f * (CGEMHMDNGBH.FDDEMIGPCKK(1f - GIANBBJADPH * GIANBBJADPH) - 1f);
		}
		return 0.5f * (CGEMHMDNGBH.FDDEMIGPCKK(1f - (GIANBBJADPH -= 2f) * GIANBBJADPH) + 1f);
	}

	public static float PDBCKBBEFJB(float GIANBBJADPH)
	{
		return 0f - CGEMHMDNGBH.EPKHNKHGELH(0.5f * GIANBBJADPH * 3.141593f) + 1f;
	}

	public static float FMKODGDBAHP(float GIANBBJADPH)
	{
		return 0f - CGEMHMDNGBH.JNKBKNIMNED(2f, -10f * GIANBBJADPH) + 1f;
	}

	public static float EOCPNOJEAHJ(float GIANBBJADPH)
	{
		return CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH, 5f);
	}

	public static float HGOBPFFIPOP(float GIANBBJADPH)
	{
		return CGEMHMDNGBH.JNKBKNIMNED(2f, 10f * (GIANBBJADPH - 1f));
	}

	public static float GEPNEHCLKAJ(float GIANBBJADPH)
	{
		if (GIANBBJADPH < 0.5f)
		{
			return -0.5f * CGEMHMDNGBH.JNKBKNIMNED(2f * GIANBBJADPH - 1f, 4f) + 0.5f;
		}
		return 0.5f * CGEMHMDNGBH.JNKBKNIMNED(2f * GIANBBJADPH - 1f, 4f) + 0.5f;
	}

	public static float OBHPLAPFFMC(float GIANBBJADPH)
	{
		if ((GIANBBJADPH *= 2f) < 1f)
		{
			return 0.5f * GIANBBJADPH * GIANBBJADPH * GIANBBJADPH;
		}
		return 0.5f * ((GIANBBJADPH -= 2f) * GIANBBJADPH * GIANBBJADPH + 2f);
	}

	public static float KFNMNOCPMFN(float GIANBBJADPH)
	{
		return CGEMHMDNGBH.JNKBKNIMNED(GIANBBJADPH - 1f, 5f) + 1f;
	}
}
