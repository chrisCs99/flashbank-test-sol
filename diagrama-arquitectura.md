# FlashBank — Arquitectura

```mermaid
flowchart TD
    CLI(["🖥️ Cliente"])

    subgraph SVC_A ["TransactionService  :5285"]
        A1["POST /transactions"]
        A2["GET /transactions"]
        A3["🔄 OutboxRelayService"]
    end

    subgraph SVC_B ["AccountService  :5220"]
        B1["GET /accounts"]
        B2["📥 Consumer"]
    end

    DB_A[("🗄️ transactions_db")]
    DB_B[("🗄️ accounts_db")]
    MQ[["🐰 RabbitMQ"]]
    CACHE[("⚡ Redis")]

    CLI -->|"crea transacción"| A1
    A1 -->|"guarda TX + outbox\nen una sola operación"| DB_A

    A3 -->|"lee pendientes"| DB_A
    A3 -->|"publica evento"| MQ

    MQ -->|"entrega mensaje"| B2
    B2 -->|"actualiza balance"| DB_B

    CLI -->|"consulta historial"| A2
    A2 <-->|"cache-aside"| CACHE
    A2 -->|"si no está en cache"| DB_A

    CLI -->|"consulta cuenta"| B1
    B1 --> DB_B

    style SVC_A fill:#0d2137,stroke:#3b82f6,color:#fff
    style SVC_B fill:#0d2137,stroke:#3b82f6,color:#fff
    style DB_A fill:#14291a,stroke:#22c55e,color:#fff
    style DB_B fill:#14291a,stroke:#22c55e,color:#fff
    style MQ fill:#2d1a00,stroke:#f59e0b,color:#fff
    style CACHE fill:#1a0d2e,stroke:#a855f7,color:#fff
    style CLI fill:#1a1a1a,stroke:#94a3b8,color:#fff
```
