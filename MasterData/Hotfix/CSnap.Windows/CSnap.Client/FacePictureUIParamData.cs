using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class FacePictureUIParamData : IParameterData
{
	public FacePictureInfo data;

	public FacePictureUIParamData(FacePictureInfo data)
	{
		this.data = data;
	}
}
