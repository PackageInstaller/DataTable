using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

public class AssetsContainer : MonoBehaviour
{
	public List<Object> objects;

	public Object Get(int index)
	{
		if (objects != null && objects.Count > index)
		{
			return objects.get_Item(index);
		}
		return null;
	}
}
