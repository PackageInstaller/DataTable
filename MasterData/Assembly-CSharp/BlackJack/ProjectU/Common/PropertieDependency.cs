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

	public void _0024mzA()
	{
		for (int i = 0; i < DependProperties.Count; i++)
		{
			DependProperties.get_Item(i)._0024mzA();
		}
		DependProperties.Clear();
		Properties.Clear();
	}

	public PropertieDependency _0024MzA(PropertiesId p1)
	{
		PropertieDependency propertieDependency = new PropertieDependency();
		propertieDependency.MainProperty = p1;
		DependProperties.Add(propertieDependency);
		propertieDependency.ParentNode = this;
		return propertieDependency;
	}

	public void _0024nzA(Fix64 p1, IPropertiesProvider p2)
	{
		Properties.Add(new PropertieResult
		{
			PropProvider = p2,
			PropValue = p1
		});
	}
}
