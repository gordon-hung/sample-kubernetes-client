namespace SampleKubernetesClient.Core;

public record NodeMetricsCstm(
	string Node,
	decimal UsageCPUInM,
	decimal UsageMemoryInMi);
