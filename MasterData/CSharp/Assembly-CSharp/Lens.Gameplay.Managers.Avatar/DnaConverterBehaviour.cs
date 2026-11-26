using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar;

public class DnaConverterBehaviour : MonoBehaviour, IDNAConverter
{
	[SerializeField]
	[FormerlySerializedAs("DNAType")]
	protected Type _dnaType;

	[SerializeField]
	[FormerlySerializedAs("DisplayValue")]
	protected string _displayValue;

	[SerializeField]
	protected int dnaTypeHash;

	[FormerlySerializedAs("PreApplyDnaAction")]
	protected DNAConvertDelegate _preApplyDnaAction;

	protected DNAConvertDelegate _applyDnaAction;

	public Type DNAType
	{
		get
		{
			return _dnaType;
		}
		set
		{
			_dnaType = value;
		}
	}

	public string DisplayValue
	{
		get
		{
			return _displayValue;
		}
		set
		{
			_displayValue = value;
		}
	}

	public virtual int DNATypeHash
	{
		get
		{
			if (dnaTypeHash == 0)
			{
				dnaTypeHash = AvatarUtils.StringToHash(DNAType.Name);
			}
			return dnaTypeHash;
		}
		set
		{
			dnaTypeHash = value;
		}
	}

	public DNAConvertDelegate PreApplyDnaAction
	{
		get
		{
			return _preApplyDnaAction;
		}
		set
		{
			_preApplyDnaAction = value;
		}
	}

	public DNAConvertDelegate ApplyDnaAction
	{
		get
		{
			return _applyDnaAction;
		}
		set
		{
			_applyDnaAction = value;
		}
	}

	public DnaConverterBehaviour()
	{
		Prepare();
	}

	public virtual void Prepare()
	{
	}
}
