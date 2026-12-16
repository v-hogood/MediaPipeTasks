using System.Runtime.InteropServices;
using Foundation;
using MediaPipeTasksAudio;
using ObjCRuntime;

namespace MediaPipeTasksAudio {
	[Native]
	public enum MPPCoreRunningMode : ulong {
		Unspecified,
		Image,
		Video,
		LiveStream,
		AudioClips,
		AudioStream
	}

	[Native]
	public enum MPPAudioRunningMode : ulong {
		Clips,
		Stream
	}

	public static class CFunctions {
		public static string MPPAudioRunningModeDisplayName (MPPAudioRunningMode runningMode) =>
			runningMode switch {
				MPPAudioRunningMode.Clips => "Audio Clips",
				MPPAudioRunningMode.Stream => "Audio Stream",
				_ => ""
			};

		public static MPPCoreRunningMode MMPCoreRunningModeFromAudioRunningMode (MPPAudioRunningMode runningMode) =>
			runningMode switch {
				MPPAudioRunningMode.Clips => MPPCoreRunningMode.AudioClips,
				MPPAudioRunningMode.Stream => MPPCoreRunningMode.AudioStream,
				_ => MPPCoreRunningMode.Unspecified
			};
	}

	[Native]
	public enum MPPDelegate : ulong {
		Default,
		Cpu,
		Gpu
	}

	[Native]
	public enum MPPAudioTranscriberModelArchitecture : ulong {
		Auto = 0,
		Omni = 1,
		TinyGemma = 2
	}

	[Native]
	public enum MPPTasksErrorCode : ulong {
		CancelledError = 1,
		UnknownError = 2,
		InvalidArgumentError = 3,
		DeadlineExceededError = 4,
		NotFoundError = 5,
		AlreadyExistsError = 6,
		PermissionDeniedError = 7,
		ResourceExhaustedError = 8,
		FailedPreconditionError = 9,
		AbortedError = 10,
		OutOfRangeError = 11,
		UnimplementedError = 12,
		InternalError = 13,
		UnavailableError = 14,
		DataLossError = 15,
		UnauthenticatedError = 16,
		AudioRecordPermissionDeniedError = 17,
		AudioRecordPermissionUndeterminedError = 18,
		AudioRecordWaitingForNewMicInputError = 19,
		AudioRecordNotTappingMicError = 20,
		First = CancelledError,
		Last = AudioRecordNotTappingMicError
	}
}
