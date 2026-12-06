using System;
using System.Collections.Generic;

public class DNGICGIPFCF : DDAGPFOHOGC
{
	private readonly Dictionary<Type, object> DCIDKODMIIO = new Dictionary<Type, object>();

	private readonly Dictionary<string, object> ADIOGLCFGNF = new Dictionary<string, object>();

	public bool EJFKOLNJNDA(string JJHIEGJDPCP, out object IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP == null)
		{
			throw new ArgumentNullException("key");
		}
		return ADIOGLCFGNF.TryGetValue(JJHIEGJDPCP, out IMBDBDFDNLH);
	}

	public void FEFCMDCNIAL(Type JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP == null)
		{
			throw new ArgumentNullException("key");
		}
		DCIDKODMIIO.set_Item(JJHIEGJDPCP, IMBDBDFDNLH);
	}

	public bool EJFKOLNJNDA(Type JJHIEGJDPCP, out object IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP == null)
		{
			throw new ArgumentNullException("key");
		}
		return DCIDKODMIIO.TryGetValue(JJHIEGJDPCP, out IMBDBDFDNLH);
	}

	public bool BPHECINOEEH(string JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP == null)
		{
			throw new ArgumentNullException("key");
		}
		return ADIOGLCFGNF.Remove(JJHIEGJDPCP);
	}

	public object GMBACJEEACH(string JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP == null)
		{
			throw new ArgumentNullException("key");
		}
		return ADIOGLCFGNF.get_Item(JJHIEGJDPCP);
	}

	public object GMBACJEEACH(Type JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP == null)
		{
			throw new ArgumentNullException("key");
		}
		return DCIDKODMIIO.get_Item(JJHIEGJDPCP);
	}

	public void FEFCMDCNIAL(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP == null)
		{
			throw new ArgumentNullException("key");
		}
		ADIOGLCFGNF.set_Item(JJHIEGJDPCP, IMBDBDFDNLH);
	}
}
