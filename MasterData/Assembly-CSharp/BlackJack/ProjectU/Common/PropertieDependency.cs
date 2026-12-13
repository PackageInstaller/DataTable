using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class PropertieDependency
{
	public PropertiesId MainProperty;

	public Fix64 PropValue;

	public List<PropertieResult> Properties = new List<PropertieResult>();

	public List<PropertieDependency> DependProperties = new List<PropertieDependency>();

	public PropertieDependency ParentNode;

	public bool TraceDetail;

	public void _0024qYA()
	{
		for (int i = 0; i < DependProperties.Count; i++)
		{
			DependProperties.get_Item(i)._0024qYA();
		}
		DependProperties.Clear();
		Properties.Clear();
	}

	public PropertieDependency _0024QYA(PropertiesId _1)
	{
		PropertieDependency propertieDependency = new PropertieDependency();
		propertieDependency.MainProperty = _1;
		DependProperties.Add(propertieDependency);
		propertieDependency.ParentNode = this;
		return propertieDependency;
	}

	public void _0024rYA(Fix64 _1, IPropertiesProvider _1)
	{
		Properties.Add(new PropertieResult
		{
			PropProvider = _1,
			PropValue = _1
		});
	}
}
