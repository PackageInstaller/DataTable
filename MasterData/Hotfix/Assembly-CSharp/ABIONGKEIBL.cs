using System.Collections.Generic;
using UnityEngine;

public class ABIONGKEIBL
{
	private readonly Dictionary<string, Queue<Material>> JEKBCECGHJP = new Dictionary<string, Queue<Material>>();

	private readonly Dictionary<Material, string> JDJOCMBEMLK = new Dictionary<Material, string>();

	private readonly Queue<Material> DMNOHPBKOFE = new Queue<Material>();

	private readonly Dictionary<Material, int> BALNDPFHCPF = new Dictionary<Material, int>();

	private readonly object EEIGLOEJKJM = new object();

	public void NIJCKENBIHJ()
	{
		lock (EEIGLOEJKJM)
		{
			while (DMNOHPBKOFE.Count > 0)
			{
				Material material = DMNOHPBKOFE.Dequeue();
				if (material != null)
				{
					Object.Destroy(material);
				}
			}
			DMNOHPBKOFE.Clear();
			JEKBCECGHJP.Clear();
			JDJOCMBEMLK.Clear();
			BALNDPFHCPF.Clear();
		}
	}

	public void DDKJHBAGJNB(Material GBHHJDCNCLH)
	{
		if (GBHHJDCNCLH == null)
		{
			return;
		}
		lock (EEIGLOEJKJM)
		{
			if (BALNDPFHCPF.ContainsKey(GBHHJDCNCLH))
			{
				BALNDPFHCPF.get_Item(GBHHJDCNCLH)++;
			}
		}
	}

	public bool IHGKNLFIMCG(Material GBHHJDCNCLH)
	{
		if (null == GBHHJDCNCLH)
		{
			return false;
		}
		string key = CKACCHDHIKE(GBHHJDCNCLH);
		if (!JEKBCECGHJP.ContainsKey(key))
		{
			return true;
		}
		return false;
	}

	private void PEEMNAONOEL(Material GBHHJDCNCLH, Material CHBEHMCJIID)
	{
		if (!(GBHHJDCNCLH == null) && !(CHBEHMCJIID == null))
		{
			GBHHJDCNCLH.CopyPropertiesFromMaterial(CHBEHMCJIID);
		}
	}

	public void GCOIBHGFMOC(Material GBHHJDCNCLH)
	{
		if (GBHHJDCNCLH == null)
		{
			return;
		}
		lock (EEIGLOEJKJM)
		{
			if (!JDJOCMBEMLK.TryGetValue(GBHHJDCNCLH, out var value))
			{
				return;
			}
			if (BALNDPFHCPF.ContainsKey(GBHHJDCNCLH))
			{
				BALNDPFHCPF.get_Item(GBHHJDCNCLH)--;
				if (BALNDPFHCPF.get_Item(GBHHJDCNCLH) > 0)
				{
					return;
				}
				BALNDPFHCPF.Remove(GBHHJDCNCLH);
			}
			if (!JEKBCECGHJP.ContainsKey(value))
			{
				JEKBCECGHJP.set_Item(value, new Queue<Material>());
			}
			JEKBCECGHJP.get_Item(value).Enqueue(GBHHJDCNCLH);
		}
	}

	private string CKACCHDHIKE(Material GBHHJDCNCLH)
	{
		return $"{GBHHJDCNCLH.shader.name}_{GBHHJDCNCLH.GetInstanceID()}";
	}

	public Material GMBACJEEACH(Material CHBEHMCJIID)
	{
		if (CHBEHMCJIID == null)
		{
			return null;
		}
		lock (EEIGLOEJKJM)
		{
			string text = CKACCHDHIKE(CHBEHMCJIID);
			if (!JEKBCECGHJP.ContainsKey(text))
			{
				JEKBCECGHJP.set_Item(text, new Queue<Material>());
			}
			Material material;
			if (JEKBCECGHJP.get_Item(text).Count > 0)
			{
				material = JEKBCECGHJP.get_Item(text).Dequeue();
				PEEMNAONOEL(material, CHBEHMCJIID);
			}
			else
			{
				material = new Material(CHBEHMCJIID);
				DMNOHPBKOFE.Enqueue(material);
			}
			JDJOCMBEMLK.set_Item(material, text);
			BALNDPFHCPF.set_Item(material, 1);
			return material;
		}
	}
}
