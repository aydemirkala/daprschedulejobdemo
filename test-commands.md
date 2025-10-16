# Test Commands for Dapr Job API Demo

## Deploy the application

```bash
kubectl apply -f k8s/deployment.yaml
kubectl apply -f k8s/service.yaml
```

## Check pod status

```bash
kubectl get pods -n test-devops -l app=daprdotnetjobapidemo
```

## View application logs

```bash
# Application logs only
kubectl logs -n test-devops -l app=daprdotnetjobapidemo -c daprdotnetjobapidemo -f

# Dapr sidecar logs
kubectl logs -n test-devops -l app=daprdotnetjobapidemo -c daprsidecar -f
```

## Port forward (for local testing)

```bash
kubectl port-forward -n test-devops deployment/daprdotnetjobapidemo 5000:5000
```

## Test endpoints (after port-forward)

### 1. Health check

```bash
curl http://localhost:5000/
```

Expected response: `Dapr Job API Demo is running!`

### 2. Schedule a job

```bash
curl -X POST http://localhost:5000/schedule-job
```

Expected response: `Job 'my-simple-job' scheduled successfully`

### 3. Delete a job

```bash
curl -X DELETE http://localhost:5000/delete-job/my-simple-job
```

Expected response: `Job 'my-simple-job' deleted successfully`

## Test from inside the cluster

If you don't want to use port-forward, you can exec into another pod:

```bash
# Get a shell in any pod
kubectl run curl-test --image=curlimages/curl -it --rm -n test-devops -- sh

# Inside the pod, run:
curl http://daprdotnetjobapidemo.test-devops.svc.cluster.local:5000/
curl -X POST http://daprdotnetjobapidemo.test-devops.svc.cluster.local:5000/schedule-job
```

## Watch for job execution

After scheduling the job, watch the logs to see it execute:

```bash
kubectl logs -n test-devops -l app=daprdotnetjobapidemo -c daprdotnetjobapidemo -f
```

You should see output like:

```
========================================
info: Program[0]
      Job 'my-simple-job' started at 10/16/2025 09:30:00
info: Program[0]
      Executing my-simple-job...
info: Program[0]
      My-simple-job completed successfully!
info: Program[0]
      Job 'my-simple-job' finished at 10/16/2025 09:30:03
========================================
```

## Cleanup

```bash
kubectl delete -f k8s/deployment.yaml
kubectl delete -f k8s/service.yaml
```

