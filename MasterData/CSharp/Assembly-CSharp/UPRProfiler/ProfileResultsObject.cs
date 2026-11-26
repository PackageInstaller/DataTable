using System;
using System.Collections.Generic;
using UnityEngine;

namespace UPRProfiler;

[Serializable]
public class ProfileResultsObject : ScriptableObject
{
	[Serializable]
	public class PropertiesField
	{
		public string PackageVersion;

		public PropertiesField(string packageVersion)
		{
			PackageVersion = packageVersion;
		}
	}

	public string ProjectId;

	public PropertiesField Properties;

	public List<ParticleSystemCheckResult> ParticleSystemCheckResults;

	public int PlayIndex;
}
