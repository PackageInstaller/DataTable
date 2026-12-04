using System;
using CSnap.UIFramework;

namespace CSnap.Client;

public class ComFilterParamData : IParameterData
{
	public ComFilterController Data;

	public Action FilterEndCallBack;
}
