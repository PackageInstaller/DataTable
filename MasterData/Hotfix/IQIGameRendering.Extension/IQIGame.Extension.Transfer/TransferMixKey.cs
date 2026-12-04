using System;
using System.Collections.Generic;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Extension.Transfer;

[Serializable]
public struct TransferMixKey
{
	public string propertyKey;

	public DataTransferType transferType;

	public GameRender.PropertyType valueType;

	public string volumeType;

	public string volumeLink;

	public string globalFeature;

	public Material usingMaterial;

	public List<MaterialProps> materialProperties;
}
