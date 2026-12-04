using System.Collections.Generic;
using UnityEngine;

namespace Flux;

public class FParticleTrackCache(FTrack track) : FTrackCache(track)
{
	private List<KeyValuePair<int, ParticleSystem.Particle[]>> _particles = new List<KeyValuePair<int, ParticleSystem.Particle[]>>();

	protected override bool BuildInternal()
	{
		FSequence sequence = Track.Sequence;
		FParticleTrack fParticleTrack = (FParticleTrack)Track;
		float currentTime = sequence.CurrentTime;
		if (currentTime >= 0f)
		{
			sequence.Stop();
		}
		_particles.Clear();
		int i = 0;
		for (int num = sequence.Length + 1; i != num; i++)
		{
			fParticleTrack.UpdateEvents(i, (float)i * fParticleTrack.Sequence.InverseFrameRate);
			ParticleSystem.Particle[] array = new ParticleSystem.Particle[fParticleTrack.ParticleSystem.main.maxParticles];
			KeyValuePair<int, ParticleSystem.Particle[]> item = new KeyValuePair<int, ParticleSystem.Particle[]>(fParticleTrack.ParticleSystem.GetParticles(array), array);
			_particles.Add(item);
		}
		sequence.Stop();
		if (currentTime >= 0f)
		{
			sequence.SetCurrentTime(currentTime);
		}
		return true;
	}

	protected override bool ClearInternal()
	{
		_particles.Clear();
		return true;
	}

	public override void GetPlaybackAt(float sequenceTime)
	{
		FParticleTrack fParticleTrack = (FParticleTrack)Track;
		int index = (int)(sequenceTime * (float)fParticleTrack.Sequence.FrameRate);
		fParticleTrack.ParticleSystem.SetParticles(_particles.get_Item(index).Value, _particles.get_Item(index).Key);
	}
}
