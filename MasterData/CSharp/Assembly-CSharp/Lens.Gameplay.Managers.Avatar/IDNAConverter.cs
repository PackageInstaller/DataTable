using System;

namespace Lens.Gameplay.Managers.Avatar;

public interface IDNAConverter
{
	Type DNAType { get; }

	string name { get; }

	string DisplayValue { get; }

	int DNATypeHash { get; }

	DNAConvertDelegate PreApplyDnaAction { get; }

	DNAConvertDelegate ApplyDnaAction { get; }

	void Prepare();
}
